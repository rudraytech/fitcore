import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Attendance, AttendanceDto } from '../../../core/services/attendance';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-attendance-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './attendance-dashboard.html',
  styleUrl: './attendance-dashboard.scss',
})
export class AttendanceDashboard implements OnInit {
  private readonly attendanceService = inject(Attendance);

  memberRecords: AttendanceDto[] = [];
  employeeRecords: AttendanceDto[] = [];

  loading = false;
  errorMessage = '';

  memberCheckedIn = 0;
  memberCheckedOut = 0;
  employeeCheckedIn = 0;
  employeeCheckedOut = 0;

  get totalSessions(): number {
    return this.memberRecords.length + this.employeeRecords.length;
  }

  get currentlyInside(): number {
    return this.memberCheckedIn + this.employeeCheckedIn;
  }

  get recentRecords(): AttendanceDto[] {
    return [
      ...this.memberRecords,
      ...this.employeeRecords
    ]
      .sort((a, b) =>
        new Date(b.checkInTime).getTime() -
        new Date(a.checkInTime).getTime()
      )
      .slice(0, 8);
  }

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.errorMessage = '';

    const today = this.getToday();

    forkJoin({
      members: this.attendanceService.getMemberAttendance(today, today),
      employees: this.attendanceService.getEmployeeAttendance(today, today)
    }).subscribe({
      next: result => {
        this.memberRecords = result.members ?? [];
        this.employeeRecords = result.employees ?? [];

        this.memberCheckedOut =
          this.memberRecords.filter(x => !!x.checkOutTime).length;

        this.memberCheckedIn =
          this.memberRecords.length - this.memberCheckedOut;

        this.employeeCheckedOut =
          this.employeeRecords.filter(x => !!x.checkOutTime).length;

        this.employeeCheckedIn =
          this.employeeRecords.length - this.employeeCheckedOut;

        this.loading = false;
      },
      error: error => {
        this.loading = false;
        this.errorMessage =
          error?.error?.message || 'Unable to load attendance dashboard.';
      }
    });
  }

  getPersonType(record: AttendanceDto): string {
    return this.memberRecords.some(x => x.id === record.id)
      ? 'Member'
      : 'Employee';
  }

  private getToday(): string {
    const date = new Date();
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }
}
