import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateManualPaymentRequest, Payment } from '../../../core/services/payment';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../../../environments/environment';

interface PaymentMember {
  id: string;
  memberCode: string;
  firstName: string;
  lastName: string;
  fullName: string;
  gymId: string;
  branchId: string;
  isActive: boolean;
}

@Component({
  selector: 'app-payment-create',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './payment-create.html',
  styleUrl: './payment-create.scss',
})
export class PaymentCreate implements OnInit {
  members: PaymentMember[] = [];
  loadingMembers = false;
  saving = false;
  errorMessage = '';

  model: CreateManualPaymentRequest = {
    memberId: '',
    membershipPlanId: null,
    amount: 0,
    taxAmount: 0,
    paymentMethod: 1,
    paymentDateUtc: new Date().toISOString().slice(0, 16),
    transactionReference: '',
    notes: ''
  };

  constructor(
    private http: HttpClient,
    private paymentService: Payment,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadMembers();
    console.log(this.members);
  }

  loadMembers(): void {
    this.loadingMembers = true;

    this.http.get<PaymentMember[]>(
      `${environment.apiUrl}/members?includeInactive=false`
    ).subscribe({
      next: result => {
        this.members = (result || []).filter(x => x.isActive);
        console.log(this.members);
        this.loadingMembers = false;
      },
      error: error => {
        this.loadingMembers = false;
        this.errorMessage =
          error.error?.message || 'Unable to load members.';
      }
    });
  }

  get selectedMember(): PaymentMember | undefined {
    return this.members.find(x => x.id === this.model.memberId);
  }

  get totalAmount(): number {
    return Number(this.model.amount || 0) +
      Number(this.model.taxAmount || 0);
  }

  save(): void {
    this.errorMessage = '';

    if (!this.model.memberId) {
      this.errorMessage = 'Please select a member.';
      return;
    }

    if (!this.model.amount || this.model.amount <= 0) {
      this.errorMessage = 'Enter a valid payment amount.';
      return;
    }

    if (Number(this.model.taxAmount || 0) < 0) {
      this.errorMessage = 'Tax amount cannot be negative.';
      return;
    }

    const member = this.selectedMember;

    if (!member) {
      this.errorMessage = 'Selected member was not found.';
      return;
    }

    const request: CreateManualPaymentRequest = {
      ...this.model,
      amount: Number(this.model.amount),
      taxAmount: Number(this.model.taxAmount || 0),
      paymentDateUtc: this.model.paymentDateUtc
        ? new Date(this.model.paymentDateUtc).toISOString()
        : undefined,
      gymId: member.gymId,
      branchId: member.branchId
    };

    this.saving = true;

    this.paymentService.createManualPayment(request).subscribe({
      next: () => {
        this.saving = false;
        this.router.navigate(['/payments']);
      },
      error: error => {
        this.saving = false;
        this.errorMessage =
          error.error?.message ||
          error.error?.title ||
          'Unable to record payment.';
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/payments']);
  }
}
