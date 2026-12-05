import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';

export interface MonthlyMemberCountDto {
  month: string;
  count: number;
}

export interface RecentMemberDto {
  id: string;
  memberCode: string;
  fullName: string;
  phone: string;
  joiningDate: string;
  isActive: boolean;
}

export interface DashboardSummaryDto {
  totalMembers: number;
  activeMembers: number;
  inactiveMembers: number;
  totalEmployees: number;
  totalBranches: number;
  memberGrowth: MonthlyMemberCountDto[];
  recentMembers: RecentMemberDto[];
}

@Injectable({
  providedIn: 'root',
})
export class DashboardService {
   private http = inject(HttpClient);

   private apiUrl = `${environment.apiUrl}/dashboard`;

    getSummary(): Observable<DashboardSummaryDto> {
    return this.http.get<DashboardSummaryDto>(
      `${this.apiUrl}/summary`
    );
  }
}
