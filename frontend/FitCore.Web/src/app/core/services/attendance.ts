import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

export interface AttendanceDto {
  id: string;
  personId: string;
  personName: string;
  personCode?: string;
  gymId: string;
  branchId: string;
  attendanceDate: string | Date;
  checkInTime: string | Date;
  checkOutTime?: string | Date | null;
  status: string;
  notes?: string | null;
}

export interface AttendanceCheckInRequest {
  personId: string;
  branchId: string;
  notes?: string | null;
}

export interface AttendanceCheckOutRequest {
  personId: string;
}

export interface AttendanceActionResponse {
  success: boolean;
  message: string;
  id?: string;
}

@Injectable({
  providedIn: 'root',
})
export class Attendance {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = environment.apiUrl.replace(/\/+$/, '');
  private readonly apiUrl = this.baseUrl.endsWith('/api')
    ? `${this.baseUrl}/attendance` : `${this.baseUrl}/attendance`;

  getMemberAttendance(
    fromDate?: string,
    toDate?: string,
    memberId?: string
  ): Observable<AttendanceDto[]> {
    let params = new HttpParams();

    if (fromDate) params = params.set('fromDate', fromDate);
    if (toDate) params = params.set('toDate', toDate);
    if (memberId) params = params.set('memberId', memberId);

    return this.http.get<AttendanceDto[]>(
      `${this.apiUrl}/members`,
      { params }
    );
  }

  getEmployeeAttendance(
    fromDate?: string,
    toDate?: string,
    employeeId?: string
  ): Observable<AttendanceDto[]> {
    let params = new HttpParams();

    if (fromDate) params = params.set('fromDate', fromDate);
    if (toDate) params = params.set('toDate', toDate);
    if (employeeId) params = params.set('employeeId', employeeId);

    return this.http.get<AttendanceDto[]>(
      `${this.apiUrl}/employees`,
      { params }
    );
  }

  memberCheckIn(
    request: AttendanceCheckInRequest
  ): Observable<AttendanceActionResponse> {
    return this.http.post<AttendanceActionResponse>(
      `${this.apiUrl}/members/check-in`,
      request
    );
  }

  memberCheckOut(
    request: AttendanceCheckOutRequest
  ): Observable<AttendanceActionResponse> {
    return this.http.post<AttendanceActionResponse>(
      `${this.apiUrl}/members/check-out`,
      request
    );
  }

  employeeCheckIn(
    request: AttendanceCheckInRequest
  ): Observable<AttendanceActionResponse> {
    return this.http.post<AttendanceActionResponse>(
      `${this.apiUrl}/employees/check-in`,
      request
    );
  }

  employeeCheckOut(
    request: AttendanceCheckOutRequest
  ): Observable<AttendanceActionResponse> {
    return this.http.post<AttendanceActionResponse>(
      `${this.apiUrl}/employees/check-out`,
      request
    );
  }
}
