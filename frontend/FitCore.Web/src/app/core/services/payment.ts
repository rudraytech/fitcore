import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface PaymentDto {
  id: string;
  memberId: string;
  memberName: string;
  memberNumber: string;
  receiptNumber: string;
  amount: number;
  taxAmount: number | null;
  totalAmount: number;
  refundAmount: number;
  currency: string;
  paymentMethod: number;
  paymentMethodName: string;
  paymentType: number;
  status: number;
  statusName: string;
  paymentDateUtc: string;
  transactionReference?: string;
  notes?: string;
}

export interface PaymentSummaryDto {
  totalCollected: number;
  totalRefunded: number;
  netCollection: number;
  pendingAmount: number;
  totalTransactions: number;
  paidTransactions: number;
  pendingTransactions: number;
  refundedTransactions: number;
}

export interface CreateManualPaymentRequest {
  memberId: string;
  membershipPlanId?: string | null;
  amount: number;
  taxAmount?: number;
  paymentMethod: number;
  paymentDateUtc?: string;
  transactionReference?: string;
  notes?: string;
  gymId?: string;
  branchId?: string;
}


@Injectable({
  providedIn: 'root',
})
export class Payment {
  private readonly apiUrl = `${environment.apiUrl}/payments`;

  constructor(private http: HttpClient) {}

  getPayments(filters?: {
    memberId?: string;
    fromDate?: string;
    toDate?: string;
    paymentMethod?: number;
    status?: number;
  }): Observable<PaymentDto[]> {
    let params = new HttpParams();

    if (filters?.memberId) params = params.set('memberId', filters.memberId);
    if (filters?.fromDate) params = params.set('fromDate', filters.fromDate);
    if (filters?.toDate) params = params.set('toDate', filters.toDate);
    if (filters?.paymentMethod != null) {
      params = params.set('paymentMethod', filters.paymentMethod);
    }
    if (filters?.status != null) {
      params = params.set('status', filters.status);
    }

    return this.http.get<PaymentDto[]>(this.apiUrl, { params });
  }

  getPayment(id: string): Observable<PaymentDto> {
    return this.http.get<PaymentDto>(`${this.apiUrl}/${id}`);
  }

  getSummary(fromDate?: string, toDate?: string): Observable<PaymentSummaryDto> {
    let params = new HttpParams();

    if (fromDate) params = params.set('fromDate', fromDate);
    if (toDate) params = params.set('toDate', toDate);

    return this.http.get<PaymentSummaryDto>(
      `${this.apiUrl}/summary`,
      { params }
    );
  }

  createManualPayment(
    request: CreateManualPaymentRequest
  ): Observable<{ id: string; message: string }> {
    return this.http.post<{ id: string; message: string }>(
      `${this.apiUrl}/manual`,
      request
    );
  }

  refund(
    id: string,
    request: {
      refundAmount: number;
      refundReference?: string;
      reason?: string;
    }
  ): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.apiUrl}/${id}/refund`,
      request
    );
  }

  cancel(id: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.apiUrl}/${id}/cancel`,
      {}
    );
  }
}
