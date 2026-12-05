import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

export interface RoleDto {
  id: string;
  name: string;
  permissionCount: number;
}

export interface PermissionDto {
  id: string;
  code: string;
  name: string;
  module: string;
  description?: string;
}

export interface RolePermissionDto {
  roleId: string;
  permissionIds: string[];
}

@Injectable({
  providedIn: 'root',
})
export class RoleService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/roles`;

  getRoles(): Observable<RoleDto[]> {
    return this.http.get<RoleDto[]>(this.apiUrl);
  }

  createRole(name: string): Observable<any> {
    return this.http.post(this.apiUrl, { name });
  }

  getPermissions(): Observable<PermissionDto[]> {
    return this.http.get<PermissionDto[]>(
      `${this.apiUrl}/permissions`
    );
  }

  getRolePermissions(roleId: string): Observable<RolePermissionDto> {
    return this.http.get<RolePermissionDto>(
      `${this.apiUrl}/${roleId}/permissions`
    );
  }

  assignPermissions(
    roleId: string,
    permissionIds: string[]
  ): Observable<any> {
    return this.http.put(
      `${this.apiUrl}/${roleId}/permissions`,
        permissionIds
    );
  }

  deleteRole(roleId: string): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${roleId}`
    );
  }
}
