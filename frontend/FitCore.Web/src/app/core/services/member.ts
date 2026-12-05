import { HttpParams, HttpClient  } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { MemberDto } from '../models/generated/api-models';

export interface CreateMemberRequest {
  gymId: string;
  branchId: string;
  memberCode: string;
  fullName: string;
  phone: string;
  email?: string;
  dateOfBirth?: string;
  gender?: string;
  address?: string;
  joiningDate: string;
}

export interface UpdateMemberRequest extends CreateMemberRequest {
  id: string;
  isActive: boolean;
}

@Injectable({
  providedIn: 'root',
})
export class MemberService {

  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/members`;

  getMembers(
    includeInactive = false,
    gymId?: string,
    branchId?: string
  ): Observable<MemberDto[]> {
    let params = new HttpParams()
      .set('includeInactive', includeInactive);

    if (gymId) params = params.set('gymId', gymId);
    if (branchId) params = params.set('branchId', branchId);

    return this.http.get<MemberDto[]>(this.apiUrl, { params });
  }

  getMember(id: string): Observable<MemberDto> {
    return this.http.get<MemberDto>(`${this.apiUrl}/${id}`);
  }

  createMember(request: CreateMemberRequest): Observable<MemberDto> {
    // return this.http.post<MemberDto>(this.apiUrl, request);
    const nameParts = (request.fullName ?? '').trim().split(/\s+/);
    
    const payload = {
    ...request,
    firstName: nameParts[0] || '',
    lastName: nameParts.slice(1).join(' ')
  };

  delete (payload as any).fullName;

  return this.http.post<MemberDto>(this.apiUrl, payload);
  }

  updateMember(
    id: string,
    request: UpdateMemberRequest
  ): Observable<MemberDto> {
    return this.http.put<MemberDto>(`${this.apiUrl}/${id}`, request);
  }

  deleteMember(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
