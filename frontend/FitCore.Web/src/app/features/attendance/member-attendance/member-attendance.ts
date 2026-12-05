import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Attendance, AttendanceDto } from '../../../core/services/attendance';

@Component({
  selector: 'app-member-attendance',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './member-attendance.html',
  styleUrl: './member-attendance.scss',
})
export class MemberAttendance implements OnInit {
  private readonly attendanceService = inject(Attendance);

  records: AttendanceDto[] = [];

  memberId = '';
  branchId = '';
  notes = '';

  filterMemberId = '';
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

    this.attendanceService.getMemberAttendance(
      this.fromDate,
      this.toDate,
      this.filterMemberId || undefined
    ).subscribe({
      next: result => {
        this.records = result ?? [];
        this.loading = false;
      },
      error: error => {
        this.loading = false;
        this.errorMessage =
          error?.error?.message || 'Unable to load member attendance.';
      }
    });
  }

  checkIn(): void {
    if (!this.memberId.trim() || !this.branchId.trim()) {
      this.errorMessage = 'Member ID and Branch ID are required.';
      return;
    }

    this.submitting = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.attendanceService.memberCheckIn({
      personId: this.memberId.trim(),
      branchId: this.branchId.trim(),
      notes: this.notes.trim() || null
    }).subscribe({
      next: response => {
        this.submitting = false;
        this.successMessage =
          response.message || 'Member checked in successfully.';
        this.memberId = '';
        this.notes = '';
        this.loadAttendance();
      },
      error: error => {
        this.submitting = false;
        this.errorMessage =
          error?.error?.message || 'Member check-in failed.';
      }
    });
  }

  checkOut(personId: string): void {
    if (!personId) return;

    this.submitting = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.attendanceService.memberCheckOut({ personId }).subscribe({
      next: response => {
        this.submitting = false;
        this.successMessage =
          response.message || 'Member checked out successfully.';
        this.loadAttendance();
      },
      error: error => {
        this.submitting = false;
        this.errorMessage =
          error?.error?.message || 'Member check-out failed.';
      }
    });
  }

  resetFilters(): void {
    this.fromDate = this.getToday();
    this.toDate = this.getToday();
    this.filterMemberId = '';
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
