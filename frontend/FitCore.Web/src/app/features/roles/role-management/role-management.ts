import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { PermissionDto, RoleDto, RoleService } from '../../../core/services/role';

@Component({
  selector: 'app-role-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './role-management.html',
  styleUrl: './role-management.scss',
})
export class RoleManagement implements OnInit {
  private roleService = inject(RoleService);

  roles: RoleDto[] = [];
  permissions: PermissionDto[] = [];

  selectedRole: RoleDto | null = null;
  selectedPermissionIds = new Set<string>();

  roleName = '';
  showCreateModal = false;
  loading = false;
  saving = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;

    this.roleService.getRoles().subscribe({
      next: result => {
        this.roles = result ?? [];
        this.loading = false;

        if (this.selectedRole) {
          const updated = this.roles.find(
            x => x.id === this.selectedRole?.id
          );

          if (updated) this.selectedRole = updated;
        }
      },
      error: error => {
        console.error(error);
        this.loading = false;
        this.errorMessage = 'Unable to load roles.';
      }
    });

    this.roleService.getPermissions().subscribe({
      next: result => this.permissions = result ?? [],
      error: error => console.error('Unable to load permissions', error)
    });
  }

  selectRole(role: RoleDto): void {
    this.selectedRole = role;
    this.errorMessage = '';
    this.successMessage = '';
    this.selectedPermissionIds.clear();

    if (role.name === 'SuperAdmin') {
      this.successMessage =
        'SuperAdmin has system-level access managed by the application.';
      return;
    }

    this.roleService.getRolePermissions(role.id).subscribe({
      next: result => {
        this.selectedPermissionIds = new Set(
          result.permissionIds ?? []
        );
      },
      error: error => {
        console.error(error);
        this.errorMessage = 'Unable to load role permissions.';
      }
    });
  }

  get modules(): string[] {
    return [...new Set(this.permissions.map(x => x.module))].sort();
  }

  getPermissionsByModule(module: string): PermissionDto[] {
    return this.permissions.filter(x => x.module === module);
  }

  isSelected(permissionId: string): boolean {
    return this.selectedPermissionIds.has(permissionId);
  }

  togglePermission(permissionId: string, checked: boolean): void {
    if (checked) {
      this.selectedPermissionIds.add(permissionId);
    } else {
      this.selectedPermissionIds.delete(permissionId);
    }
  }

  isModuleSelected(module: string): boolean {
    const items = this.getPermissionsByModule(module);

    return items.length > 0 &&
      items.every(x => this.isSelected(x.id));
  }

  toggleModule(module: string, checked: boolean): void {
    for (const permission of this.getPermissionsByModule(module)) {
      this.togglePermission(permission.id, checked);
    }
  }

  savePermissions(): void {
    if (!this.selectedRole ||
        this.selectedRole.name === 'SuperAdmin') {
      return;
    }

    this.saving = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.roleService.assignPermissions(
      this.selectedRole.id,
      [...this.selectedPermissionIds]
    ).subscribe({
      next: () => {
        this.saving = false;
        this.successMessage = 'Permissions saved successfully.';
        this.loadData();
      },
      error: error => {
        console.error(error);
        this.saving = false;
        this.errorMessage =
          error?.error?.message ||
          error?.error ||
          'Unable to save permissions.';
      }
    });
  }

  openCreateRole(): void {
    this.roleName = '';
    this.errorMessage = '';
    this.showCreateModal = true;
  }

  createRole(): void {
    const name = this.roleName.trim();

    if (!name) {
      this.errorMessage = 'Please enter a role name.';
      return;
    }

    this.saving = true;
    this.errorMessage = '';

    this.roleService.createRole(name).subscribe({
      next: () => {
        this.saving = false;
        this.showCreateModal = false;
        this.roleName = '';
        this.loadData();
      },
      error: error => {
        this.saving = false;
        this.errorMessage =
          error?.error?.message ||
          error?.error ||
          'Unable to create role.';
      }
    });
  }

  deleteRole(role: RoleDto): void {
    if (!confirm(`Delete role "${role.name}"?`)) return;

    this.roleService.deleteRole(role.id).subscribe({
      next: () => {
        if (this.selectedRole?.id === role.id) {
          this.selectedRole = null;
          this.selectedPermissionIds.clear();
        }

        this.loadData();
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ||
          error?.error ||
          'Unable to delete role.';
      }
    });
  }

  isSystemRole(role: RoleDto): boolean {
    return [
      'SuperAdmin',
      'Admin',
      'BranchAdmin',
      'Receptionist',
      'Accountant',
      'HRManager',
      'Trainer',
      'Member'
    ].includes(role.name);
  }
}
