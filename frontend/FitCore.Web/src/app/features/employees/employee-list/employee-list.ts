import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateEmployeeRequest, EmployeeService } from '../../../core/services/employee';
import { GymGroupService } from '../../../core/services/gym';
import { BranchService } from '../../../core/services/branch';
import { BranchDto, EmployeeDto, GymGroupDto } from '../../../core/models/generated/api-models';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.scss',
})
export class EmployeeList implements OnInit {
  private readonly employeeService = inject(EmployeeService);
  private readonly gymService = inject(GymGroupService);
  private readonly branchService = inject(BranchService);

  employees: EmployeeDto[] = [];
  gyms: GymGroupDto[] = [];
  branches: BranchDto[] = [];

  searchText = '';
  selectedStatus = 'all';
  loading = false;
  saving = false;
  showModal = false;

  isSuperAdmin = false;
  isAdmin = false;
  isBranchAdmin = false;

  form: CreateEmployeeRequest = this.emptyForm();

  private get roles(): string[] {
    try {
      return JSON.parse(localStorage.getItem('roles') || '[]');
    } catch {
      return [];
    }
  }

  get filteredEmployees(): EmployeeDto[] {
    const search = this.searchText.trim().toLowerCase();

    return this.employees.filter(employee => {
      const matchesSearch =
        `${employee.firstName} ${employee.lastName}`
          .toLowerCase().includes(search) ||
        employee.employeeCode?.toLowerCase().includes(search) ||
        employee.email?.toLowerCase().includes(search) ||
        (employee.phoneNumber ?? '').includes(search);

      const matchesStatus =
        this.selectedStatus === 'all' ||
        (this.selectedStatus === 'active' && employee.isActive) ||
        (this.selectedStatus === 'inactive' && !employee.isActive);

      return matchesSearch && matchesStatus;
    });
  }

  get activeCount(): number {
    return this.employees.filter(x => x.isActive).length;
  }

  get inactiveCount(): number {
    return this.employees.filter(x => !x.isActive).length;
  }

  ngOnInit(): void {
    this.isSuperAdmin = this.roles.some(x => x.toLowerCase() === 'superadmin');
    this.isAdmin = this.roles.some(x => x.toLowerCase() === 'admin');
    this.isBranchAdmin = this.roles.some(x => x.toLowerCase() === 'branchadmin');

    this.loadEmployees();
    this.loadDropdowns();
  }

  emptyForm(): CreateEmployeeRequest {
    return {
      gymId: null,
      branchId: null,
      employeeCode: '',
      firstName: '',
      lastName: '',
      email: '',
      phoneNumber: '',
      department: '',
      designation: '',
      dateOfJoining: new Date().toISOString().substring(0, 10)
    };
  }

  loadEmployees(): void {
    this.loading = true;

    this.employeeService.getEmployees().subscribe({
      next: result => {
        this.employees = result ?? [];
        this.loading = false;
      },
      error: error => {
        console.error('Unable to load employees:', error);
        this.loading = false;
      }
    });
  }

  loadDropdowns(): void {
    if (this.isSuperAdmin) {
      this.gymService.getGymGroups(false).subscribe({
        next: result => this.gyms = result ?? [],
        error: error => console.error('Unable to load Gym Groups:', error)
      });
    }

    if (this.isAdmin) {
      const gymId = localStorage.getItem('gymId');

      this.form.gymId = gymId;

      if (gymId) {
        this.loadBranches(gymId);
      }
    }

    if (this.isBranchAdmin) {
      this.form.gymId = localStorage.getItem('gymId');
      this.form.branchId = localStorage.getItem('branchId');
    }
  }

  onGymChange(gymId: string | null): void {
    this.form.gymId = gymId;
    this.form.branchId = null;
    this.branches = [];

    if (gymId) {
      this.loadBranches(gymId);
    }
  }

  loadBranches(gymId: string): void {
    this.branchService.getBranches(false, gymId).subscribe({
      next: result => this.branches = result ?? [],
      error: error => console.error('Unable to load branches:', error)
    });
  }

  openAddEmployee(): void {
    this.form = this.emptyForm();
    this.branches = [];

    if (this.isAdmin || this.isBranchAdmin) {
      this.form.gymId = localStorage.getItem('gymId');
    }

    if (this.isBranchAdmin) {
      this.form.branchId = localStorage.getItem('branchId');
    }

    if (this.isAdmin && this.form.gymId) {
      this.loadBranches(this.form.gymId);
    }

    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
  }

  saveEmployee(): void {
    if (
      !this.form.employeeCode.trim() ||
      !this.form.firstName.trim() ||
      !this.form.lastName.trim() ||
      !this.form.email.trim() ||
      !this.form.department.trim() ||
      !this.form.designation.trim() ||
      !this.form.dateOfJoining
    ) {
      alert('Please complete all required fields.');
      return;
    }

    if (this.isSuperAdmin && !this.form.gymId) {
      alert('Please select a Gym Group.');
      return;
    }

    if (!this.form.branchId) {
      alert('Please select a Branch.');
      return;
    }

    this.saving = true;

    const request: CreateEmployeeRequest = {
      ...this.form,
      gymId: this.isSuperAdmin
        ? this.form.gymId
        : localStorage.getItem('gymId'),
      branchId: this.isBranchAdmin
        ? localStorage.getItem('branchId')
        : this.form.branchId,
      employeeCode: this.form.employeeCode.trim(),
      firstName: this.form.firstName.trim(),
      lastName: this.form.lastName.trim(),
      email: this.form.email.trim(),
      department: this.form.department.trim(),
      designation: this.form.designation.trim()
    };

    this.employeeService.createEmployee(request).subscribe({
      next: () => {
        this.saving = false;
        this.closeModal();
        this.loadEmployees();
      },
      error: error => {
        console.error('Unable to create employee:', error);
        this.saving = false;
        alert(error.error?.message || error.error?.title || 'Unable to create employee.');
      }
    });
  }

  getInitials(employee: EmployeeDto): string {
    return `${employee.firstName?.charAt(0)}${employee.lastName?.charAt(0)}`.toUpperCase();
  }

}
