import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Payment, PaymentDto, PaymentSummaryDto } from '../../../core/services/payment';

@Component({
  selector: 'app-payment-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './payment-list.html',
  styleUrl: './payment-list.scss',
})
export class PaymentList implements OnInit {
  payments: PaymentDto[] = [];
  summary?: PaymentSummaryDto;

  loading = false;
  errorMessage = '';

  fromDate = '';
  toDate = '';
  searchText = '';
  selectedMethod = '';
  selectedStatus = '';

  constructor(private paymentService: Payment) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.errorMessage = '';

    const filters = {
      fromDate: this.fromDate || undefined,
      toDate: this.toDate || undefined,
      paymentMethod: this.selectedMethod
        ? Number(this.selectedMethod)
        : undefined,
      status: this.selectedStatus
        ? Number(this.selectedStatus)
        : undefined
    };

    this.paymentService.getPayments(filters).subscribe({
      next: result => {
        this.payments = result || [];
        this.loading = false;
      },
      error: error => {
        this.loading = false;
        this.errorMessage =
          error.error?.message || 'Unable to load payments.';
      }
    });

    this.paymentService
      .getSummary(this.fromDate || undefined, this.toDate || undefined)
      .subscribe({
        next: result => this.summary = result,
        error: () => this.summary = undefined
      });
  }

  get filteredPayments(): PaymentDto[] {
    const search = this.searchText.trim().toLowerCase();

    if (!search) return this.payments;

    return this.payments.filter(x =>
      x.memberName.toLowerCase().includes(search) ||
      x.memberNumber.toLowerCase().includes(search) ||
      x.receiptNumber.toLowerCase().includes(search)
    );
  }

  getMethodName(method: number): string {
    return ({
      1: 'Cash',
      2: 'UPI',
      3: 'Card',
      4: 'Bank Transfer',
      5: 'Cheque',
      6: 'Online'
    } as Record<number, string>)[method] || 'Unknown';
  }

  getStatusClass(status: number): string {
    switch (status) {
      case 1: return 'status-pending';
      case 2: return 'status-paid';
      case 3: return 'status-failed';
      case 4: return 'status-cancelled';
      case 5: return 'status-partial';
      case 6: return 'status-refunded';
      default: return '';
    }
  }

  resetFilters(): void {
    this.fromDate = '';
    this.toDate = '';
    this.selectedMethod = '';
    this.selectedStatus = '';
    this.searchText = '';
    this.loadData();
  }
}
