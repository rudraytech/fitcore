
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  CreateUserRequest,
  UserDto,
  UserService
} from '../../../core/services/user';

import { GymGroupService } from '../../../core/services/gym';
import { BranchService } from '../../../core/services/branch';

import {
  GymGroupDto,
  BranchDto
} from '../../../core/models/generated/api-models';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-list.html',
  styleUrl: './user-list.scss',
})
export class UserList implements OnInit {

  private readonly userService = inject(UserService);
  private readonly gymGroupService = inject(GymGroupService);
  private readonly branchService = inject(BranchService);

  users: UserDto[] = [];
  branches: BranchDto[] = [];
  gyms: GymGroupDto[] = [];

  searchText = '';
  selectedStatus = 'all';
  selectedRole = 'all';

  loading = false;
  saving = false;
  showModal = false;
  editingId: string | null = null;

  roles = [
    'Admin',
    'BranchAdmin',
    'Receptionist',
    'Accountant',
    'HRManager',
    'Trainer',
    'Member'
  ];

  form: CreateUserRequest = this.emptyForm();

  private get currentRoles(): string[] {
    try {
      return JSON.parse(localStorage.getItem('roles') || '[]');
    } catch {
      return [];
    }
  }

  get isSuperAdmin(): boolean {
    return this.currentRoles.some(
      x => x.toLowerCase() === 'superadmin'
    );
  }

  get isAdmin(): boolean {
    return this.currentRoles.some(
      x => x.toLowerCase() === 'admin'
    );
  }

  get isBranchAdmin(): boolean {
    return this.currentRoles.some(
      x => x.toLowerCase() === 'branchadmin'
    );
  }

  get filteredUsers(): UserDto[] {
    const search = this.searchText.trim().toLowerCase();

    return this.users.filter(user => {
      const fullName =
        `${user.firstName ?? ''} ${user.lastName ?? ''}`.toLowerCase();

      const matchesSearch =
        fullName.includes(search) ||
        (user.email ?? '').toLowerCase().includes(search) ||
        (user.phoneNumber ?? '').includes(search);

      const matchesStatus =
        this.selectedStatus === 'all' ||
        (this.selectedStatus === 'active' && user.isActive) ||
        (this.selectedStatus === 'inactive' && !user.isActive);

      const matchesRole =
        this.selectedRole === 'all' ||
        user.role === this.selectedRole;

      return matchesSearch && matchesStatus && matchesRole;
    });
  }

  get activeCount(): number {
    return this.users.filter(x => x.isActive).length;
  }

  get inactiveCount(): number {
    return this.users.filter(x => !x.isActive).length;
  }

  ngOnInit(): void {
    this.loadUsers();
    this.loadDropdowns();
  }

  emptyForm(): CreateUserRequest {
    return {
      firstName: '',
      lastName: '',
      email: '',
      phoneNumber: '',
      password: '',
      role: 'Member',
      gymId: null,
      branchId: null
    };
  }

  loadUsers(): void {
    this.loading = true;

    this.userService.getUsers().subscribe({
      next: result => {
        this.users = result ?? [];
        this.loading = false;
      },
      error: error => {
        console.error('Unable to load users:', error);
        this.loading = false;
      }
    });
  }

  // Load dropdowns according to logged-in role
  loadDropdowns(): void {

    // SuperAdmin: Load all Gym Groups
    if (this.isSuperAdmin) {
      this.gymGroupService.getGymGroups(false).subscribe({
        next: result => {
          this.gyms = result ?? [];
        },
        error: error => {
          console.error('Unable to load Gym Groups:', error);
        }
      });

      return;
    }

    // Admin: Gym ID comes from localStorage
    if (this.isAdmin) {
      const gymId = localStorage.getItem('gymId');

      if (gymId) {
        this.form.gymId = gymId;
        this.loadBranches(gymId);
      } else {
        console.error('Gym ID not found in localStorage.');
      }

      return;
    }

    // BranchAdmin: Gym ID and Branch ID come from localStorage
    if (this.isBranchAdmin) {
      this.form.gymId = localStorage.getItem('gymId');
      this.form.branchId = localStorage.getItem('branchId');
    }
  }

  // SuperAdmin calls this when selecting a Gym Group
  onGymChange(gymId: string | null): void {
  // Update selected Gym Group
  this.form.gymId = gymId;

  // Clear previous branch selection and list
  this.form.branchId = null;
  this.branches = [];

  // Load branches for selected Gym Group
  if (!gymId) {
    return;
  }

  this.branchService.getBranches(false, gymId).subscribe({
    next: result => {
      this.branches = result ?? [];
      console.log('Branches loaded:', this.branches);
    },
    error: error => {
      console.error('Unable to load branches:', error);
    }
  });
}

  // Load branches for selected Gym Group
  loadBranches(gymId: string): void {
    this.branchService.getBranches(false, gymId).subscribe({
      next: result => {
        this.branches = result ?? [];
      },
      error: error => {
        console.error('Unable to load branches:', error);
      }
    });
  }

  openAddUser(): void {
    this.editingId = null;
    this.form = this.emptyForm();
    this.branches = [];

    if (this.isAdmin || this.isBranchAdmin) {
      this.form.gymId = localStorage.getItem('gymId');
    }

    if (this.isBranchAdmin) {
      this.form.branchId = localStorage.getItem('branchId');
    }

    // Admin: reload branches when opening Add User
    if (this.isAdmin && this.form.gymId) {
      this.loadBranches(this.form.gymId);
    }

    this.showModal = true;
  }

  openEditUser(user: UserDto): void {
    this.editingId = user.id;

    this.form = {
      firstName: user.firstName,
      lastName: user.lastName,
      email: user.email,
      phoneNumber: user.phoneNumber ?? '',
      password: '',
      role: user.role ?? 'Member',
      gymId: user.gymId ?? null,
      branchId: user.branchId ?? null
    };

    if (this.form.gymId && (this.isSuperAdmin || this.isAdmin)) {
      this.loadBranches(this.form.gymId);
    }

    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
  }

  saveUser(): void {
    if (
      !this.form.firstName.trim() ||
      !this.form.lastName.trim() ||
      !this.form.email.trim() ||
      !this.form.role
    ) {
      alert('Please fill all required fields.');
      return;
    }

    if (!this.editingId && !this.form.password.trim()) {
      alert('Password is required.');
      return;
    }

    if (!this.form.gymId && !this.isSuperAdmin) {
      alert('Gym ID is missing.');
      return;
    }

    if (!this.form.branchId && this.isBranchAdmin) {
      alert('Branch ID is missing.');
      return;
    }

    this.saving = true;

    const request: CreateUserRequest = {
      ...this.form,
      firstName: this.form.firstName.trim(),
      lastName: this.form.lastName.trim(),
      email: this.form.email.trim(),

      // Enforce the logged-in user's organization scope
      gymId: this.isSuperAdmin
        ? this.form.gymId
        : localStorage.getItem('gymId'),

      branchId: this.isBranchAdmin
        ? localStorage.getItem('branchId')
        : this.form.branchId
    };

    const operation = this.editingId
      ? this.userService.updateUser(this.editingId, request)
      : this.userService.createUser(request);

    operation.subscribe({
      next: () => {
        this.saving = false;
        this.closeModal();
        this.loadUsers();
      },
      error: error => {
        console.error('Unable to save user:', error);
        this.saving = false;
        alert(error.error?.message || 'Unable to save user.');
      }
    });
  }

  toggleStatus(user: UserDto): void {
    const newStatus = !user.isActive;

    if (!confirm(
      `Are you sure you want to ${newStatus ? 'activate' : 'deactivate'} this user?`
    )) {
      return;
    }

    this.userService.changeStatus(user.id, newStatus).subscribe({
      next: () => this.loadUsers(),
      error: error => {
        console.error('Unable to update user status:', error);
      }
    });
  }

  getInitials(user: UserDto): string {
    return `${user.firstName?.charAt(0) ?? ''}${user.lastName?.charAt(0) ?? ''}`
      .toUpperCase();
  }
}
