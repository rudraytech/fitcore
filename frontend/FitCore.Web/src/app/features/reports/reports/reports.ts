import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AttendanceReport, DashboardReport, FinancialReport, MemberReport, MonthlyReportItem, Report, ReportFilter } from '../../../core/services/report';

// Define ReportTab
type ReportTab =
  | 'dashboard'
  | 'financial'
  | 'members'
  | 'attendance';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './reports.html',
  styleUrl: './reports.scss',
})
export class Reports implements OnInit {
  private readonly reportService = inject(Report);

  activeTab: ReportTab = 'dashboard';

  fromDate = '';
  toDate = '';

  loading = false;
  errorMessage = '';

  dashboard: DashboardReport | null = null;
  financial: FinancialReport | null = null;
  members: MemberReport | null = null;
  attendance: AttendanceReport | null = null;

  ngOnInit(): void {
    this.loadReports();
  }

  setTab(tab: ReportTab): void {
    this.activeTab = tab;
  }

  loadReports(): void {
    if (this.fromDate && this.toDate &&
        this.fromDate > this.toDate) {
      this.errorMessage = 'From date cannot be after To date.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    const filter: ReportFilter = {
      fromUtc: this.fromDate || undefined,
      toUtc: this.toDate || undefined
    };

    let completed = 0;
    let failed = false;

    const finish = (): void => {
      completed++;

      if (completed === 4) {
        this.loading = false;

        if (failed && !this.errorMessage) {
          this.errorMessage = 'Some reports could not be loaded.';
        }
      }
    };

    this.reportService.getDashboard(filter).subscribe({
      next: result => this.dashboard = result,
      error: () => {
        failed = true;
        this.errorMessage = 'Unable to load dashboard report.';
      },
      complete: finish
    });

    this.reportService.getFinancial(filter).subscribe({
      next: result => this.financial = result,
      error: () => {
        failed = true;
        this.errorMessage = 'Unable to load financial report.';
      },
      complete: finish
    });

    this.reportService.getMembers(filter).subscribe({
      next: result => this.members = result,
      error: () => {
        failed = true;
        this.errorMessage = 'Unable to load member report.';
      },
      complete: finish
    });

    this.reportService.getAttendance(filter).subscribe({
      next: result => this.attendance = result,
      error: () => {
        failed = true;
        this.errorMessage = 'Unable to load attendance report.';
      },
      complete: finish
    });
  }

  resetFilters(): void {
    this.fromDate = '';
    this.toDate = '';
    this.loadReports();
  }

  get maxRevenue(): number {
    return Math.max(
      1,
      ...(this.dashboard?.monthlyRevenue.map(x => x.amount) ?? [])
    );
  }

  get maxExpenses(): number {
    return Math.max(
      1,
      ...(this.dashboard?.monthlyExpenses.map(x => x.amount) ?? [])
    );
  }

  get maxCollection(): number {
    return Math.max(
      1,
      ...(this.financial?.monthlyCollection.map(x => x.amount) ?? [])
    );
  }

  get maxAttendance(): number {
    return Math.max(
      1,
      ...(this.attendance?.monthlyAttendance.map(x => x.amount) ?? [])
    );
  }

  // Member registrations
  get maxMemberRegistrations(): number {
    return Math.max(
      1,
      ...(this.members?.monthlyRegistrations.map(x => x.amount) ?? [])
    );
  }

  barHeight(value: number, max: number): number {
    if (value <= 0) return 0;
    return Math.max(3, (value / max) * 100);
  }

  formatCurrency(value: number | null | undefined): string {
    return new Intl.NumberFormat('en-IN', {
      style: 'currency',
      currency: 'INR',
      maximumFractionDigits: 0
    }).format(value ?? 0);
  }

  formatNumber(value: number | null | undefined): string {
    return new Intl.NumberFormat('en-IN').format(value ?? 0);
  }

  trackByMonth(index: number, item: MonthlyReportItem): string {
    return `${item.month}-${index}`;
  }
}
