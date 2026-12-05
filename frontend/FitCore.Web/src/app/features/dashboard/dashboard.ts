import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import {
  DashboardService,
  DashboardSummaryDto,
  MonthlyMemberCountDto
} from '../../core/services/dashboard';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard implements OnInit {

  private dashboardService = inject(DashboardService);
  
  dashboard: DashboardSummaryDto = {
    totalMembers: 0,
    activeMembers: 0,
    inactiveMembers: 0,
    totalEmployees: 0,
    totalBranches: 0,
    memberGrowth: [],
    recentMembers: []
  };

  loading = false;
  errorMessage = '';

  get userName(): string {
    return (
      localStorage.getItem('firstName') ||
      localStorage.getItem('fullName') ||
      'User'
    );
  }

  get maxGrowth(): number {
    return Math.max(
      1,
      ...this.dashboard.memberGrowth.map(x => x.count)
    );
  }

  get activePercentage(): number {
    if (!this.dashboard.totalMembers) return 0;

    return Math.round(
      (this.dashboard.activeMembers /
        this.dashboard.totalMembers) * 100
    );
  }

  get inactivePercentage(): number {
    return 100 - this.activePercentage;
  }

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.errorMessage = '';

    this.dashboardService.getSummary().subscribe({
      next: result => {
        this.dashboard = result;
        this.loading = false;
      },
      error: error => {
        console.error('Dashboard loading failed:', error);
        this.errorMessage =
          error?.error?.message ||
          'Unable to load dashboard data. Please try again.';
        this.loading = false;
      }
    });
  }

  barHeight(item: MonthlyMemberCountDto): number {
    return Math.max(
      item.count > 0 ? 5 : 0,
      (item.count / this.maxGrowth) * 100
    );
  }

  get today(): Date {
    return new Date();
  }
}
