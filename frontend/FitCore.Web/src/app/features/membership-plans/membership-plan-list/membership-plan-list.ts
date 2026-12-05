import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MembershipPlan, MembershipPlanDto } from '../../../core/services/membership-plan';
import { Router } from '@angular/router';

@Component({
  selector: 'app-membership-plan-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './membership-plan-list.html',
  styleUrl: './membership-plan-list.scss',
})
export class MembershipPlanList implements OnInit {
  private service = inject(MembershipPlan);
  private router = inject(Router);

  plans: MembershipPlanDto[] = [];

  loading = false;
  errorMessage = '';
  successMessage = '';

  searchText = '';
  statusFilter = 'all';

  ngOnInit(): void {
    this.loadPlans();
  }

  loadPlans(): void {
    this.loading = true;
    this.errorMessage = '';

    this.service.getPlans(true).subscribe({
      next: result => {
        this.plans = result ?? [];
        this.loading = false;
      },
      error: error => {
        this.loading = false;
        this.errorMessage =
          error?.error?.message || 'Unable to load membership plans.';
      }
    });
  }

  get filteredPlans(): MembershipPlanDto[] {
    const search = this.searchText.trim().toLowerCase();

    return this.plans.filter(plan => {
      const matchesSearch =
        !search ||
        plan.name.toLowerCase().includes(search) ||
        plan.code.toLowerCase().includes(search);

      const matchesStatus =
        this.statusFilter === 'all' ||
        (this.statusFilter === 'active' && plan.isActive) ||
        (this.statusFilter === 'inactive' && !plan.isActive);

      return matchesSearch && matchesStatus;
    });
  }

  get totalPlans(): number {
    return this.plans.length;
  }

  get activePlans(): number {
    return this.plans.filter(x => x.isActive).length;
  }

  get inactivePlans(): number {
    return this.plans.filter(x => !x.isActive).length;
  }

  addPlan(): void {
    this.router.navigate(['/membership-plans/create']);
  }

  editPlan(plan: MembershipPlanDto): void {
    this.router.navigate(['/membership-plans/edit', plan.id]);
  }

  toggleStatus(plan: MembershipPlanDto): void {
    const nextStatus = !plan.isActive;

    if (!confirm(
      `Are you sure you want to ${nextStatus ? 'activate' : 'deactivate'} ${plan.name}?`
    )) {
      return;
    }

    this.service.updateStatus(plan.id, nextStatus).subscribe({
      next: () => {
        this.successMessage = 'Membership plan status updated.';
        this.loadPlans();
      },
      error: error => {
        this.errorMessage =
          error?.error?.message || 'Unable to update plan status.';
      }
    });
  }

  formatDuration(days: number): string {
    if (days === 30) return '1 Month';
    if (days === 90) return '3 Months';
    if (days === 180) return '6 Months';
    if (days === 365) return '1 Year';

    return `${days} Days`;
  }
}
