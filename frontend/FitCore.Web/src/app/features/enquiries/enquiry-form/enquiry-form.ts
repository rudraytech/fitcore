import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { EnquiryService } from '../../../core/services/enquiry';
import { ActivatedRoute, Router } from '@angular/router';
import { CreateEnquiryRequest, EnquiryStatus, UpdateEnquiryRequest } from '../../../core/models/enquiry.model';
import { BranchDto, GymGroupDto } from '../../../core/models/generated/api-models';
import { GymGroupService } from '../../../core/services/gym';
import { BranchService } from '../../../core/services/branch';

@Component({
  selector: 'app-enquiry-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './enquiry-form.html',
  styleUrl: './enquiry-form.scss',
})
export class EnquiryForm implements OnInit {
  constructor(
  private gymGroupService: GymGroupService,
  private branchService: BranchService
) {}
  private fb = inject(FormBuilder);
  private service = inject(EnquiryService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  id: string | null = null;
  loading = false;
  saving = false;
  errorMessage = '';
  gymGroups: GymGroupDto[] = [];
  branches: BranchDto[] = [];

  isSuperAdmin = false;
  isAdmin = false;

  selectedGymId = '';

  branchesLoading = false;

  readonly statuses = EnquiryStatus;

  form = this.fb.group({
    gymId: [''],
    branchId: ['', Validators.required],
    name: ['', [Validators.required, Validators.maxLength(150)]],
    mobileNumber: ['', [
      Validators.required,
      Validators.pattern(/^[0-9+\-\s]{7,20}$/)
    ]],
    email: ['', Validators.email],
    membershipPlan: [''],
    enquirySource: ['Walk-in', Validators.required],
    followUpDate: [''],
    status: [EnquiryStatus.New, Validators.required],
    remarks: ['']
  });

  ngOnInit(): void {
    this.id = this.route.snapshot.paramMap.get('id');
    this.initializeGymAndBranch();

    if (this.id) {
      this.loadEnquiry(this.id);
    }
  }

  loadEnquiry(id: string): void {
    this.loading = true;

    this.service.getById(id).subscribe({
      next: enquiry => {
        this.form.patchValue({
          gymId: enquiry.gymId,
          branchId: enquiry.branchId,
          name: enquiry.name,
          mobileNumber: enquiry.mobileNumber,
          email: enquiry.email ?? '',
          membershipPlan: enquiry.membershipPlan ?? '',
          enquirySource: enquiry.enquirySource,
          followUpDate: enquiry.followUpDate?.substring(0, 10) ?? '',
          status: enquiry.status,
          remarks: enquiry.remarks ?? ''
        });

        this.loading = false;
      },
      error: error => {
        this.errorMessage = error.error?.message || 'Unable to load enquiry.';
        this.loading = false;
      }
    });
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    this.errorMessage = '';

    const value = this.form.getRawValue();

    if (this.id) {
      const request: UpdateEnquiryRequest = {
        branchId: value.branchId!,
        name: value.name!,
        mobileNumber: value.mobileNumber!,
        email: value.email || undefined,
        membershipPlan: value.membershipPlan || undefined,
        enquirySource: value.enquirySource!,
        followUpDate: value.followUpDate || undefined,
        status: value.status!,
        remarks: value.remarks || undefined
      };

      this.service.update(this.id, request).subscribe({
        next: () => this.router.navigate(['/enquiries']),
        error: error => {
          this.errorMessage = error.error?.message || 'Unable to update enquiry.';
          this.saving = false;
        }
      });
    } else {
      const request: CreateEnquiryRequest = {
        gymId: value.gymId || undefined,
        branchId: value.branchId!,
        name: value.name!,
        mobileNumber: value.mobileNumber!,
        email: value.email || undefined,
        membershipPlan: value.membershipPlan || undefined,
        enquirySource: value.enquirySource!,
        followUpDate: value.followUpDate || undefined,
        remarks: value.remarks || undefined
      };

      this.service.create(request).subscribe({
        next: () => this.router.navigate(['/enquiries']),
        error: error => {
          this.errorMessage = error.error?.message || 'Unable to create enquiry.';
          this.saving = false;
        }
      });
    }
  }

  private initializeGymAndBranch(): void {
  const roles: string[] = JSON.parse(
    localStorage.getItem('roles') || '[]'
  );

  this.isSuperAdmin = roles.includes('SuperAdmin');
  this.isAdmin = roles.includes('Admin');

  if (this.isSuperAdmin) {
    this.loadGymGroups();
    return;
  }

  if (this.isAdmin) {
    this.selectedGymId = localStorage.getItem('gymId') || '';

    if (this.selectedGymId) {
      this.loadBranches(this.selectedGymId);
    } else {
      this.errorMessage = 'Gym information is missing. Please login again.';
    }
  }
}

loadGymGroups(): void {
  this.gymGroupService.getGymGroups(false).subscribe({
    next: (response) => {
      this.gymGroups = response || [];
    },
    error: (error) => {
      console.error('Error loading gym groups:', error);
      this.errorMessage = 'Unable to load gym groups.';
    }
  });
}

onGymChange(gymId: string): void {
  this.selectedGymId = gymId;

  // Reset previously selected branch
  this.form.patchValue({
    branchId: ''
  });

  this.branches = [];

  if (gymId) {
    this.loadBranches(gymId);
  }
}

loadBranches(gymId: string): void {
  this.branchesLoading = true;

  this.branchService.getBranches(false, gymId).subscribe({
    next: (response) => {
      this.branches = response || [];
      this.branchesLoading = false;
    },
    error: (error) => {
      console.error('Error loading branches:', error);
      this.branches = [];
      this.branchesLoading = false;
      this.errorMessage = 'Unable to load branches.';
    }
  });
}

  cancel(): void {
    this.router.navigate(['/enquiries']);
  }
}
