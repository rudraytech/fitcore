import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeDto } from '../models/generated/api-models';
import { environment } from '../../../environments/environment';

export interface CreateEmployeeRequest {
  gymId: string | null;
  branchId: string | null;
  employeeCode: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string | null;
  department: string;
  designation: string;
  dateOfJoining: string;
}

@Injectable({
  providedIn: 'root',
})
export class EmployeeService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/employees`;

  getEmployees(includeInactive = true, gymId?: string, branchId?: string):
    Observable<EmployeeDto[]> {

    let params = new HttpParams()
      .set('includeInactive', includeInactive);

    // Only SuperAdmin needs to select a Gym/Branch filter.
    const roles: string[] = JSON.parse(
      localStorage.getItem('roles') || '[]'
    );

    const isSuperAdmin = roles.some(
      role => role.toLowerCase() === 'superadmin'
    );

    if (isSuperAdmin && gymId) {
      params = params.set('gymId', gymId);
    }

    if (isSuperAdmin && branchId) {
      params = params.set('branchId', branchId);
    }

    return this.http.get<EmployeeDto[]>(this.apiUrl, { params });
  }

  createEmployee(request: CreateEmployeeRequest):
    Observable<EmployeeDto> {
    return this.http.post<EmployeeDto>(this.apiUrl, request);
  }
}
