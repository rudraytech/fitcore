import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export enum ExpenseCategory {
  Rent = 1,
  Electricity = 2,
  Water = 3,
  Salary = 4,
  Equipment = 5,
  Maintenance = 6,
  Marketing = 7,
  Internet = 8,
  Cleaning = 9,
  Stationery = 10,
  Insurance = 11,
  Other = 12
}

export enum ExpensePaymentMethod {
  Cash = 1,
  UPI = 2,
  Card = 3,
  BankTransfer = 4,
  Cheque = 5
}

export enum ExpenseStatus {
  Pending = 1,
  Paid = 2,
  Cancelled = 3
}

export interface ExpenseDto {
  id: string;
  expenseNumber: string;
  title: string;
  description?: string;
  category: ExpenseCategory;
  amount: number;
  taxAmount: number;
  totalAmount: number;
  currency: string;
  expenseDateUtc: string;
  paymentMethod: ExpensePaymentMethod;
  status: ExpenseStatus;
  vendorName?: string;
  invoiceNumber?: string;
  transactionReference?: string;
  paidAtUtc?: string;
  notes?: string;
}

export interface ExpenseSummaryDto {
  totalExpenses: number;
  paidExpenses: number;
  pendingExpenses: number;
  cancelledExpenses: number;
  totalCount: number;
  paidCount: number;
  pendingCount: number;
  currentMonthExpenses: number;
}

export interface ExpenseRequest {
  gymId?: string;
  branchId?: string;
  title: string;
  description?: string;
  category: ExpenseCategory;
  amount: number;
  taxAmount: number;
  expenseDateUtc: string;
  paymentMethod: ExpensePaymentMethod;
  status: ExpenseStatus;
  vendorName?: string;
  invoiceNumber?: string;
  transactionReference?: string;
  notes?: string;
}

@Injectable({
  providedIn: 'root',
})
export class Expense {
  private readonly apiUrl = `${environment.apiUrl}/expenses`;

  constructor(private http: HttpClient) {}

  getExpenses(filters?: {
    fromDate?: string;
    toDate?: string;
    category?: number | null;
    status?: number | null;
    search?: string;
  }): Observable<ExpenseDto[]> {

    let params = new HttpParams();

    if (filters?.fromDate)
      params = params.set('fromDate', filters.fromDate);

    if (filters?.toDate)
      params = params.set('toDate', filters.toDate);

    if (filters?.category)
      params = params.set('category', filters.category);

    if (filters?.status)
      params = params.set('status', filters.status);

    if (filters?.search)
      params = params.set('search', filters.search);

    return this.http.get<ExpenseDto[]>(this.apiUrl, { params });
  }

  getExpense(id: string): Observable<ExpenseDto> {
    return this.http.get<ExpenseDto>(`${this.apiUrl}/${id}`);
  }

  getSummary(): Observable<ExpenseSummaryDto> {
    return this.http.get<ExpenseSummaryDto>(
      `${this.apiUrl}/summary`
    );
  }

  createExpense(request: ExpenseRequest): Observable<string> {
    return this.http.post<string>(this.apiUrl, request);
  }

  updateExpense(
    id: string,
    request: ExpenseRequest
  ): Observable<boolean> {
    return this.http.put<boolean>(
      `${this.apiUrl}/${id}`,
      request
    );
  }

  deleteExpense(id: string): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );
  }
}
