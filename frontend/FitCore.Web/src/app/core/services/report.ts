import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

export interface MonthlyReportItem {
  month: string;
  amount: number;
}

export interface DashboardReport {
  totalMembers: number;
  activeMembers: number;
  inactiveMembers: number;
  newMembersThisMonth: number;

  totalRevenue: number;
  totalRefunds: number;
  netRevenue: number;

  totalExpenses: number;
  paidExpenses: number;
  pendingExpenses: number;
  netProfit: number;

  todayAttendance: number;
  totalBranches: number;

  monthlyRevenue: MonthlyReportItem[];
  monthlyExpenses: MonthlyReportItem[];
}

export interface FinancialReport {
  totalCollection: number;
  totalRefunds: number;
  netCollection: number;

  totalExpenses: number;
  paidExpenses: number;
  pendingExpenses: number;

  netProfit: number;

  totalPayments: number;
  successfulPayments: number;
  refundedPayments: number;

  monthlyCollection: MonthlyReportItem[];
  monthlyExpense: MonthlyReportItem[];
}

export interface MemberReport {
  totalMembers: number;
  activeMembers: number;
  inactiveMembers: number;
  newMembers: number;
  monthlyRegistrations: MonthlyReportItem[];
}

export interface AttendanceReport {
  totalVisits: number;
  uniqueMembers: number;
  todayVisits: number;
  averageVisitsPerDay: number;
  monthlyAttendance: MonthlyReportItem[];
}

export interface ReportFilter {
  fromUtc?: string;
  toUtc?: string;
  gymId?: string;
  branchId?: string;
}

@Injectable({
  providedIn: 'root',
})
export class Report {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/reports`;

  private buildParams(filter?: ReportFilter): HttpParams {
    let params = new HttpParams();

    if (filter?.fromUtc) {
      params = params.set('fromUtc', filter.fromUtc);
    }

    if (filter?.toUtc) {
      params = params.set('toUtc', filter.toUtc);
    }

    if (filter?.gymId) {
      params = params.set('gymId', filter.gymId);
    }

    if (filter?.branchId) {
      params = params.set('branchId', filter.branchId);
    }

    return params;
  }

  getDashboard(filter?: ReportFilter): Observable<DashboardReport> {
    return this.http.get<DashboardReport>(
      `${this.apiUrl}/dashboard`,
      { params: this.buildParams(filter) }
    );
  }

  getFinancial(filter?: ReportFilter): Observable<FinancialReport> {
    return this.http.get<FinancialReport>(
      `${this.apiUrl}/financial`,
      { params: this.buildParams(filter) }
    );
  }

  getMembers(filter?: ReportFilter): Observable<MemberReport> {
    return this.http.get<MemberReport>(
      `${this.apiUrl}/members`,
      { params: this.buildParams(filter) }
    );
  }

  getAttendance(filter?: ReportFilter): Observable<AttendanceReport> {
    return this.http.get<AttendanceReport>(
      `${this.apiUrl}/attendance`,
      { params: this.buildParams(filter) }
    );
  }
}
