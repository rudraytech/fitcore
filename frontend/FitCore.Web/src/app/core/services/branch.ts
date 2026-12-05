import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { BranchDto } from '../models/generated/api-models';

export interface CreateBranchRequest {
  gymId: string;
  name: string;
  code: string;
  description: string | null;
  email: string | null;
  phoneNumber: string | null;
  countryId: string | null;
  stateId: string | null;
  cityId: string | null;
  address: string | null;
  postalCodeId: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class BranchService {
  private readonly http = inject(HttpClient);

   private readonly apiUrl = `${environment.apiUrl}/branches`;

   private getUserRoles(): string[] {
    try {
      return JSON.parse(localStorage.getItem('roles') || '[]');
    } catch {
      return [];
    }
  }

  private getAdminGymId(): string | null {
    const roles = this.getUserRoles();

    if (roles.some(role => role.toLowerCase() === 'admin')) {
      return localStorage.getItem('gymId');
    }

    return null;
  }

   getBranches(
  includeInactive = true,
  gymGroupId?: string
): Observable<BranchDto[]> {

  let params = new HttpParams()
    .set('includeInactive', includeInactive);

  const roles = this.getUserRoles();

  if (roles.some(role => role.toLowerCase() === 'admin')) {
    // Admin: use Gym ID from localStorage
    const gymId = this.getAdminGymId();

    if (gymId) {
      params = params.set('gymId', gymId);
    }
  }
  else if (roles.some(role => role.toLowerCase() === 'superadmin')) {
    // SuperAdmin: use selected Gym Group ID
    if (gymGroupId) {
      params = params.set('gymId', gymGroupId);
    }
  }

  return this.http.get<BranchDto[]>(this.apiUrl, { params });
}

  createBranch(request: CreateBranchRequest): Observable<BranchDto> {
    return this.http.post<BranchDto>(this.apiUrl, request);
  }

  updateBranch(
    id: string,
    request: CreateBranchRequest
  ): Observable<BranchDto> {
    return this.http.put<BranchDto>(`${this.apiUrl}/${id}`, request);
  }

  deleteBranch(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
