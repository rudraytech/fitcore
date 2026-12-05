import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Attendance, AttendanceDto } from '../../../core/services/attendance';

@Component({
  selector: 'app-employee-attendance',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employee-attendance.html',
  styleUrl: './employee-attendance.scss',
})
export class EmployeeAttendance implements OnInit {
  private readonly attendanceService = inject(Attendance);

  records: AttendanceDto[] = [];

  employeeId = '';
  branchId = '';
  notes = '';

  filterEmployeeId = '';
  fromDate = this.getToday();
  toDate = this.getToday();

  loading = false;
  submitting = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadAttendance();
  }

  loadAttendance(): void {
    this.loading = true;
    this.errorMessage = '';

    this.attendanceService.getEmployeeAttendance(
      this.fromDate,
      this.toDate,
      this.filterEmployeeId || undefined
    ).subscribe({
      next: result => {
        this.records = result ?? [];
        this.loading = false;
      },
      error: error => {
        this.loading = false;
        this.errorMessage =
          error?.error?.message || 'Unable to load employee attendance.';
      }
    });
  }

  checkIn(): void {
    if (!this.employeeId.trim() || !this.branchId.trim()) {
      this.errorMessage = 'Employee ID and Branch ID are required.';
      return;
    }

    this.submitting = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.attendanceService.employeeCheckIn({
      personId: this.employeeId.trim(),
      branchId: this.branchId.trim(),
      notes: this.notes.trim() || null
    }).subscribe({
      next: response => {
        this.submitting = false;
        this.successMessage =
          response.message || 'Employee checked in successfully.';
        this.employeeId = '';
        this.notes = '';
        this.loadAttendance();
      },
      error: error => {
        this.submitting = false;
        this.errorMessage =
          error?.error?.message || 'Employee check-in failed.';
      }
    });
  }

  checkOut(personId: string): void {
    if (!personId) return;

    this.submitting = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.attendanceService.employeeCheckOut({ personId }).subscribe({
      next: response => {
        this.submitting = false;
        this.successMessage =
          response.message || 'Employee checked out successfully.';
        this.loadAttendance();
      },
      error: error => {
        this.submitting = false;
        this.errorMessage =
          error?.error?.message || 'Employee check-out failed.';
      }
    });
  }

  resetFilters(): void {
    this.fromDate = this.getToday();
    this.toDate = this.getToday();
    this.filterEmployeeId = '';
    this.loadAttendance();
  }

  private getToday(): string {
    const date = new Date();
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }
}
