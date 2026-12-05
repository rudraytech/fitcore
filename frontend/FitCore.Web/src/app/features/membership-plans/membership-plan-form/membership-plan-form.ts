import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MembershipPlan, MembershipPlanDto, MembershipPlanRequest } from '../../../core/services/membership-plan';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

interface GymGroupOption {
  id: string;
  name: string;
}

interface BranchOption {
  id: string;
  name: string;
  gymId?: string;
}

@Component({
  selector: 'app-membership-plan-form',
  standalone: true,
  imports: [FormsModule, CommonModule, RouterModule],
  templateUrl: './membership-plan-form.html',
  styleUrl: './membership-plan-form.scss',
})
export class MembershipPlanForm implements OnInit {
  private service = inject(MembershipPlan);
  private http = inject(HttpClient);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  private baseUrl = environment.apiUrl.replace(/\/+$/, '');

  private apiBase = this.baseUrl.endsWith('/api')
    ? this.baseUrl
    : `${this.baseUrl}/api`;

  gymGroups: GymGroupOption[] = [];
  branches: BranchOption[] = [];

  isEditMode = false;
  planId = '';
  loading = false;
  submitting = false;

  errorMessage = '';
  successMessage = '';

  isSuperAdmin = false;
  isBranchAdmin = false;

  model: MembershipPlanRequest = {
    gymId: '',
    branchId: null,
    name: '',
    code: '',
    description: '',
    durationInDays: 30,
    price: 0,
    registrationFee: 0,
    taxPercentage: 18
  };

  ngOnInit(): void {
    this.readUserScope();

    this.planId = this.route.snapshot.paramMap.get('id') ?? '';
    this.isEditMode = !!this.planId;

    this.loadGymGroups();

    if (this.isEditMode) {
      this.loadPlan();
    }
  }

  private readUserScope(): void {
    const roles = this.getStoredRoles();

    this.isSuperAdmin = roles.includes('SuperAdmin');
    this.isBranchAdmin = roles.includes('BranchAdmin');

    const gymId = localStorage.getItem('gymId') ?? '';
    const branchId = localStorage.getItem('branchId');

    if (!this.isSuperAdmin) {
      this.model.gymId = gymId;
    }

    if (this.isBranchAdmin && branchId) {
      this.model.branchId = branchId;
    }
  }

  private getStoredRoles(): string[] {
    const stored = localStorage.getItem('roles');

    if (!stored) {
      return [];
    }

    try {
      const parsed: unknown = JSON.parse(stored);

      if (Array.isArray(parsed)) {
        return parsed.map(x => String(x));
      }

      return [String(parsed)];
    } catch {
      return [stored];
    }
  }

  loadGymGroups(): void {
    let params = new HttpParams().set('includeInactive', true);

    this.http.get<GymGroupOption[]>(
      `${this.apiBase}/gym-groups`,
      { params }
    ).subscribe({
      next: result => {
        this.gymGroups = result ?? [];

        if (this.model.gymId) {
          this.loadBranches(this.model.gymId);
        }
      },
      error: error => {
        this.errorMessage =
          error?.error?.message || 'Unable to load gym groups.';
      }
    });
  }

  onGymChange(): void {
    this.model.branchId = this.isBranchAdmin
      ? this.model.branchId
      : null;

    if (this.model.gymId) {
      this.loadBranches(this.model.gymId);
    } else {
      this.branches = [];
    }
  }

  loadBranches(gymId: string): void {
    let params = new HttpParams()
      .set('includeInactive', true)
      .set('gymId', gymId);

    this.http.get<BranchOption[]>(
      `${this.apiBase}/branches`,
      { params }
    ).subscribe({
      next: result => {
        this.branches = result ?? [];
      },
      error: error => {
        this.errorMessage =
          error?.error?.message || 'Unable to load branches.';
      }
    });
  }

  loadPlan(): void {
    this.loading = true;

    this.service.getPlan(this.planId).subscribe({
      next: (plan: MembershipPlanDto) => {
        this.model = {
          gymId: plan.gymId,
          branchId: plan.branchId ?? null,
          name: plan.name,
          code: plan.code,
          description: plan.description ?? '',
          durationInDays: plan.durationInDays,
          price: plan.price,
          registrationFee: plan.registrationFee,
          taxPercentage: plan.taxPercentage
        };

        if (this.model.gymId) {
          this.loadBranches(this.model.gymId);
        }

        this.loading = false;
      },
      error: error => {
        this.loading = false;
        this.errorMessage =
          error?.error?.message || 'Unable to load membership plan.';
      }
    });
  }

  setDuration(days: number): void {
    this.model.durationInDays = days;
  }

  save(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.model.gymId) {
      this.errorMessage = 'Please select a gym group.';
      return;
    }

    if (!this.model.name.trim()) {
      this.errorMessage = 'Please enter plan name.';
      return;
    }

    if (!this.model.code.trim()) {
      this.errorMessage = 'Please enter plan code.';
      return;
    }

    if (this.model.durationInDays <= 0) {
      this.errorMessage = 'Duration must be greater than zero.';
      return;
    }

    if (
      this.model.price < 0 ||
      this.model.registrationFee < 0 ||
      this.model.taxPercentage < 0 ||
      this.model.taxPercentage > 100
    ) {
      this.errorMessage = 'Please enter valid pricing and tax values.';
      return;
    }

    this.submitting = true;

    const request: MembershipPlanRequest = {
      ...this.model,
      name: this.model.name.trim(),
      code: this.model.code.trim().toUpperCase(),
      description: this.model.description?.trim() || null
    };

    const operation = this.isEditMode
      ? this.service.updatePlan(this.planId, request)
      : this.service.createPlan(request);

    operation.subscribe({
      next: () => {
        this.submitting = false;
        this.successMessage = this.isEditMode
          ? 'Membership plan updated successfully.'
          : 'Membership plan created successfully.';

        this.router.navigate(['/membership-plans']);
      },
      error: (error: any) => {
        console.error('Error saving membership plan:', error);
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/membership-plans']);
  }
}
