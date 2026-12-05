import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateMemberRequest, MemberService, UpdateMemberRequest } from '../../../core/services/member';
import { GymGroupService } from '../../../core/services/gym';
import { BranchService } from '../../../core/services/branch';
import { MemberDto } from '../../../core/models/generated/api-models';

@Component({
  selector: 'app-member',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './member.html',
  styleUrl: './member.scss',
})
export class Member implements OnInit {
  private memberService = inject(MemberService);
  private gymService = inject(GymGroupService);
  private branchService = inject(BranchService);

  members: MemberDto[] = [];
  filteredMembers: MemberDto[] = [];

  gyms: any[] = [];
  branches: any[] = [];

  searchText = '';
  statusFilter = 'all';
  loading = false;

  showModal = false;
  isEditMode = false;
  saving = false;
  errorMessage = '';

  roles: string[] = [];
  isSuperAdmin = false;
  isAdmin = false;
  isBranchAdmin = false;
  isReceptionist = false;

  form: CreateMemberRequest & { id?: string; isActive: boolean } = this.emptyForm();

  ngOnInit(): void {
    this.roles = this.getRoles();

    this.isSuperAdmin = this.hasRole('SuperAdmin');
    this.isAdmin = this.hasRole('Admin');
    this.isBranchAdmin = this.hasRole('BranchAdmin');
    this.isReceptionist = this.hasRole('Receptionist');

    this.loadDropdowns();
  }

  private emptyForm(): CreateMemberRequest & {
    id?: string;
    isActive: boolean;
  } {
    return {
      gymId: '',
      branchId: '',
      memberCode: '',
      fullName: '',
      phone: '',
      email: '',
      dateOfBirth: '',
      gender: '',
      address: '',
      joiningDate: new Date().toISOString().substring(0, 10),
      isActive: true
    };
  }

  private getRoles(): string[] {
    try {
      const value = localStorage.getItem('roles');
      if (!value) return [];

      const parsed = JSON.parse(value);
      return Array.isArray(parsed) ? parsed : [parsed];
    } catch {
      return [];
    }
  }

  private hasRole(role: string): boolean {
    return this.roles.some(x => x.toLowerCase() === role.toLowerCase());
  }

  get gymId(): string {
    return localStorage.getItem('gymId') ?? '';
  }

  get branchId(): string {
    return localStorage.getItem('branchId') ?? '';
  }

  loadDropdowns(): void {
    if (this.isSuperAdmin) {
      this.gymService.getGymGroups(false).subscribe({
        next: result => this.gyms = result ?? [],
        error: err => console.error('Unable to load Gym Groups', err)
      });
    } else {
      this.form.gymId = this.gymId;

      if (this.isBranchAdmin || this.isReceptionist) {
        this.form.branchId = this.branchId;
      }

      this.loadBranches(this.form.gymId);
    }

    this.loadMembers();
  }

  onGymChange(gymId: string): void {
    this.form.gymId = gymId;
    this.form.branchId = '';
    this.branches = [];

    if (gymId) this.loadBranches(gymId);
  }

  loadBranches(gymId: string): void {
    if (!gymId) {
      this.branches = [];
      return;
    }

    this.branchService.getBranches(false, gymId).subscribe({
      next: result => {
        this.branches = result ?? [];
      },
      error: err => console.error('Unable to load branches', err)
    });
  }

  loadMembers(): void {
    this.loading = true;

    const gymId = this.isSuperAdmin ? undefined : this.gymId;
    const branchId =
      this.isBranchAdmin || this.isReceptionist
        ? this.branchId
        : undefined;

    this.memberService.getMembers(true, gymId, branchId).subscribe({
      next: result => {
        this.members = result ?? [];
        this.applyFilters();
        this.loading = false;
      },
      error: err => {
        console.error(err);
        this.loading = false;
      }
    });
  }

  applyFilters(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredMembers = this.members.filter(member => {
      const matchesSearch =
        !search ||
        member.fullName?.toLowerCase().includes(search) ||
        member.memberCode?.toLowerCase().includes(search) ||
        member.phone?.toLowerCase().includes(search) ||
        (member.email ?? '').toLowerCase().includes(search);

      const matchesStatus =
        this.statusFilter === 'all' ||
        (this.statusFilter === 'active' && member.isActive) ||
        (this.statusFilter === 'inactive' && !member.isActive);

      return matchesSearch && matchesStatus;
    });
  }

  openAddMember(): void {
    this.isEditMode = false;
    this.errorMessage = '';
    this.form = this.emptyForm();

    if (!this.isSuperAdmin) {
      this.form.gymId = this.gymId;
    }

    if (this.isBranchAdmin || this.isReceptionist) {
      this.form.branchId = this.branchId;
    } else if (!this.isSuperAdmin) {
      this.loadBranches(this.form.gymId);
    }

    this.showModal = true;
  }

  openEditMember(member: MemberDto): void {
    this.isEditMode = true;
    this.errorMessage = '';

    this.form = {
      id: member.id,
      gymId: member.gymId ?? '',
      branchId: member.branchId ?? '',
      memberCode: member.memberCode ?? '',
      fullName: member.fullName ?? '',
      phone: member.phone ?? '',
      email: member.email ?? '',
      dateOfBirth: member.dateOfBirth ? new Date(member.dateOfBirth).toISOString().substring(0, 10)
  : '',
      gender: member.gender ?? '',
      address: member.address ?? '',
      joiningDate: member.joiningDate ? new Date(member.joiningDate).toDateString().substring(0, 10) : '',
      isActive: member.isActive ?? false
    };

    if (this.isSuperAdmin) {
      this.loadBranches(member.gymId!);
    }

    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.errorMessage = '';
  }

  saveMember(): void {
    if (
      !this.form.memberCode.trim() ||
      !this.form.fullName.trim() ||
      !this.form.phone.trim() ||
      !this.form.branchId ||
      !this.form.gymId ||
      !this.form.joiningDate
    ) {
      this.errorMessage = 'Please fill in all required fields.';
      return;
    }

    const payload: CreateMemberRequest = {
      gymId: this.form.gymId,
      branchId: this.form.branchId,
      memberCode: this.form.memberCode.trim(),
      fullName: this.form.fullName.trim(),
      phone: this.form.phone.trim(),
      email: this.form.email || undefined,
      dateOfBirth: this.form.dateOfBirth || undefined,
      gender: this.form.gender || undefined,
      address: this.form.address || undefined,
      joiningDate: this.form.joiningDate
    };

    this.saving = true;
    this.errorMessage = '';

    if (this.isEditMode && this.form.id) {
      const updatePayload: UpdateMemberRequest = {
        ...payload,
        id: this.form.id,
        isActive: this.form.isActive
      };

      this.memberService.updateMember(this.form.id, updatePayload).subscribe({
        next: () => this.finishSave(),
        error: err => this.handleSaveError(err)
      });
    } else {
      this.memberService.createMember(payload).subscribe({
        next: () => this.finishSave(),
        error: err => this.handleSaveError(err)
      });
    }
  }

  private finishSave(): void {
    this.saving = false;
    this.closeModal();
    this.loadMembers();
  }

  private handleSaveError(err: any): void {
    this.saving = false;
    this.errorMessage =
      err?.error?.message ||
      err?.error?.title ||
      err?.error ||
      'Unable to save member. Please check the entered details.';
  }

  deleteMember(member: MemberDto): void {
    if (!confirm(`Deactivate member ${member.fullName}?`)) return;

    this.memberService.deleteMember(member.id!).subscribe({
      next: () => this.loadMembers(),
      error: err => console.error('Unable to deactivate member', err)
    });
  }

  get activeCount(): number {
    return this.members.filter(x => x.isActive).length;
  }

  get inactiveCount(): number {
    return this.members.filter(x => !x.isActive).length;
  }
}
