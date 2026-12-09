import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { CreateEnquiryRequest, Enquiry, EnquiryDashboard, UpdateEnquiryRequest } from '../models/enquiry.model';

@Injectable({
  providedIn: 'root',
})
export class EnquiryService {
  private http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/enquiries`;

  getAll(
    includeInactive = false,
    gymId?: string,
    branchId?: string
  ): Observable<Enquiry[]> {
    let params = new HttpParams()
      .set('includeInactive', includeInactive);

    if (gymId) {
      params = params.set('gymId', gymId);
    }

    if (branchId) {
      params = params.set('branchId', branchId);
    }

    return this.http.get<Enquiry[]>(this.apiUrl, { params });
  }

  getById(id: string): Observable<Enquiry> {
    return this.http.get<Enquiry>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateEnquiryRequest): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(
      this.apiUrl,
      request
    );
  }

  update(
    id: string,
    request: UpdateEnquiryRequest
  ): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${id}`,
      request
    );
  }

  convert(id: string): Observable<{
    message: string;
    memberId: string;
  }> {
    return this.http.post<{
      message: string;
      memberId: string;
    }>(`${this.apiUrl}/${id}/convert`, {});
  }

  getDashboard(
    gymId?: string,
    branchId?: string
  ): Observable<EnquiryDashboard> {
    let params = new HttpParams();

    if (gymId) params = params.set('gymId', gymId);
    if (branchId) params = params.set('branchId', branchId);

    return this.http.get<EnquiryDashboard>(
      `${this.apiUrl}/dashboard`,
      { params }
    );
  }

}
