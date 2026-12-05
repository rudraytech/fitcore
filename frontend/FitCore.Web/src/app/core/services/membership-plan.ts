
import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

export interface MembershipPlanDto {
  id: string;
  gymId: string;
  branchId?: string | null;
  name: string;
  code: string;
  description?: string | null;
  durationInDays: number;
  price: number;
  registrationFee: number;
  taxPercentage: number;
  isActive: boolean;
}

export interface MembershipPlanRequest {
  gymId?: string;
  branchId?: string | null;
  name: string;
  code: string;
  description?: string | null;
  durationInDays: number;
  price: number;
  registrationFee: number;
  taxPercentage: number;
}

export interface MembershipPlanSaveResponse {
  id?: string;
  success?: boolean;
}

@Injectable({
  providedIn: 'root',
})
export class MembershipPlan {

  private http = inject(HttpClient);

  private baseUrl = environment.apiUrl.replace(/\/+$/, '');

  private apiUrl = this.baseUrl.endsWith('/api')
    ? `${this.baseUrl}/membership-plans`
    : `${this.baseUrl}/api/membership-plans`;

  getPlans(
    includeInactive = true,
    gymId?: string,
    branchId?: string
  ): Observable<MembershipPlanDto[]> {

    let params = new HttpParams()
      .set('includeInactive', includeInactive);

    if (gymId) {
      params = params.set('gymId', gymId);
    }

    if (branchId) {
      params = params.set('branchId', branchId);
    }

    return this.http.get<MembershipPlanDto[]>(this.apiUrl, { params });
  }

  getPlan(id: string): Observable<MembershipPlanDto> {
    return this.http.get<MembershipPlanDto>(`${this.apiUrl}/${id}`);
  }

  createPlan(
    request: MembershipPlanRequest
  ): Observable<MembershipPlanSaveResponse> {

    return this.http.post<MembershipPlanSaveResponse>(
      this.apiUrl,
      request
    );
  }

  updatePlan(
    id: string,
    request: MembershipPlanRequest
  ): Observable<MembershipPlanSaveResponse> {

    return this.http.put<MembershipPlanSaveResponse>(
      `${this.apiUrl}/${id}`,
      {
        gymId: request.gymId,
        branchId: request.branchId,
        name: request.name,
        code: request.code,
        description: request.description,
        durationInDays: request.durationInDays,
        price: request.price,
        registrationFee: request.registrationFee,
        taxPercentage: request.taxPercentage
      }
    );
  }

  updateStatus(
    id: string,
    isActive: boolean
  ): Observable<{ success: boolean }> {

    return this.http.patch<{ success: boolean }>(
      `${this.apiUrl}/${id}/status`,
      { isActive }
    );
  }
}
