import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

export interface UserDto {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  role?: string;
  gymId?: string | null;
  branchId?: string | null;
  isActive: boolean;
}

export interface CreateUserRequest {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  password: string;
  role: string;
  gymId: string | null;
  branchId: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/users`;

  private getRoles(): string[] {
    try {
      return JSON.parse(localStorage.getItem('roles') || '[]');
    } catch {
      return [];
    }
  }

  getUsers(): Observable<UserDto[]> {
    let params = new HttpParams();

    const roles = this.getRoles();
    const gymId = localStorage.getItem('gymId');
    const branchId = localStorage.getItem('branchId');

    if (roles.some(x => x.toLowerCase() === 'admin') && gymId) {
      params = params.set('gymId', gymId);
    }

    if (roles.some(x => x.toLowerCase() === 'branchadmin') && branchId) {
      params = params.set('branchId', branchId);
    }

    return this.http.get<UserDto[]>(this.baseUrl, { params });
  }

  createUser(request: CreateUserRequest): Observable<UserDto> {
    const roles = this.getRoles();

    const payload = { ...request };

    if (roles.some(x => x.toLowerCase() === 'admin')) {
      payload.gymId = localStorage.getItem('gymId');
    }

    if (roles.some(x => x.toLowerCase() === 'branchadmin')) {
      payload.gymId = localStorage.getItem('gymId');
      payload.branchId = localStorage.getItem('branchId');
    }

    return this.http.post<UserDto>(this.baseUrl, payload);
  }

  updateUser(id: string, request: Partial<CreateUserRequest>): Observable<UserDto> {
    return this.http.put<UserDto>(`${this.baseUrl}/${id}`, request);
  }

  changeStatus(id: string, isActive: boolean): Observable<void> {
    return this.http.patch<void>(
      `${this.baseUrl}/${id}/status`,
      { isActive }
    );
  }
}
