import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Expense, ExpenseCategory, ExpenseDto, ExpensePaymentMethod, ExpenseRequest, ExpenseStatus, ExpenseSummaryDto } from '../../../core/services/expense';

@Component({
  selector: 'app-expense-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './expense-list.html',
  styleUrl: './expense-list.scss',
})
export class ExpenseList {
  expenses: ExpenseDto[] = [];

  summary: ExpenseSummaryDto = {
    totalExpenses: 0,
    paidExpenses: 0,
    pendingExpenses: 0,
    cancelledExpenses: 0,
    totalCount: 0,
    paidCount: 0,
    pendingCount: 0,
    currentMonthExpenses: 0
  };

  loading = false;
  saving = false;
  showForm = false;
  editingId: string | null = null;

  errorMessage = '';
  successMessage = '';

  categories = [
    { id: ExpenseCategory.Rent, name: 'Rent' },
    { id: ExpenseCategory.Electricity, name: 'Electricity' },
    { id: ExpenseCategory.Water, name: 'Water' },
    { id: ExpenseCategory.Salary, name: 'Salary' },
    { id: ExpenseCategory.Equipment, name: 'Equipment' },
    { id: ExpenseCategory.Maintenance, name: 'Maintenance' },
    { id: ExpenseCategory.Marketing, name: 'Marketing' },
    { id: ExpenseCategory.Internet, name: 'Internet' },
    { id: ExpenseCategory.Cleaning, name: 'Cleaning' },
    { id: ExpenseCategory.Stationery, name: 'Stationery' },
    { id: ExpenseCategory.Insurance, name: 'Insurance' },
    { id: ExpenseCategory.Other, name: 'Other' }
  ];

  paymentMethods = [
    { id: ExpensePaymentMethod.Cash, name: 'Cash' },
    { id: ExpensePaymentMethod.UPI, name: 'UPI' },
    { id: ExpensePaymentMethod.Card, name: 'Card' },
    { id: ExpensePaymentMethod.BankTransfer, name: 'Bank Transfer' },
    { id: ExpensePaymentMethod.Cheque, name: 'Cheque' }
  ];

  statuses = [
    { id: ExpenseStatus.Pending, name: 'Pending' },
    { id: ExpenseStatus.Paid, name: 'Paid' },
    { id: ExpenseStatus.Cancelled, name: 'Cancelled' }
  ];

  filters = {
    search: '',
    fromDate: '',
    toDate: '',
    category: null as number | null,
    status: null as number | null
  };

  form: ExpenseRequest = this.emptyForm();

  constructor(
    private expenseService: Expense
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  emptyForm(): ExpenseRequest {
    return {
      title: '',
      description: '',
      category: ExpenseCategory.Other,
      amount: 0,
      taxAmount: 0,
      expenseDateUtc: new Date().toISOString().substring(0, 10),
      paymentMethod: ExpensePaymentMethod.Cash,
      status: ExpenseStatus.Pending,
      vendorName: '',
      invoiceNumber: '',
      transactionReference: '',
      notes: ''
    };
  }

  loadData(): void {
    this.loadSummary();
    this.loadExpenses();
  }

  loadSummary(): void {
    this.expenseService.getSummary().subscribe({
      next: result => this.summary = result,
      error: error => {
        this.errorMessage =
          error.userMessage || 'Unable to load expense summary.';
      }
    });
  }

  loadExpenses(): void {
    this.loading = true;
    this.errorMessage = '';

    this.expenseService.getExpenses(this.filters).subscribe({
      next: result => {
        this.expenses = result;
        this.loading = false;
      },
      error: error => {
        this.loading = false;
        this.errorMessage =
          error.userMessage || 'Unable to load expenses.';
      }
    });
  }

  applyFilters(): void {
    this.loadExpenses();
  }

  resetFilters(): void {
    this.filters = {
      search: '',
      fromDate: '',
      toDate: '',
      category: null,
      status: null
    };

    this.loadExpenses();
  }

  openCreate(): void {
    this.editingId = null;
    this.form = this.emptyForm();
    this.showForm = true;
    this.errorMessage = '';
    this.successMessage = '';
  }

  openEdit(expense: ExpenseDto): void {
    this.editingId = expense.id;

    this.form = {
      title: expense.title,
      description: expense.description,
      category: expense.category,
      amount: expense.amount,
      taxAmount: expense.taxAmount,
      expenseDateUtc: expense.expenseDateUtc.substring(0, 10),
      paymentMethod: expense.paymentMethod,
      status: expense.status,
      vendorName: expense.vendorName,
      invoiceNumber: expense.invoiceNumber,
      transactionReference: expense.transactionReference,
      notes: expense.notes
    };

    this.showForm = true;
    this.errorMessage = '';
  }

  closeForm(): void {
    this.showForm = false;
    this.editingId = null;
  }

  
saveExpense(): void {
  this.errorMessage = '';
  this.successMessage = '';

  if (!this.form.title?.trim()) {
    this.errorMessage = 'Expense title is required.';
    return;
  }

  if (this.form.amount <= 0) {
    this.errorMessage = 'Enter a valid expense amount.';
    return;
  }

  if (this.form.taxAmount < 0) {
    this.errorMessage = 'Tax amount cannot be negative.';
    return;
  }

  const request: ExpenseRequest = {
    ...this.form,
    expenseDateUtc: new Date(
      `${this.form.expenseDateUtc}T00:00:00Z`
    ).toISOString()
  };

  this.saving = true;

  if (this.editingId) {
    // UPDATE EXPENSE
    const id = this.editingId;

    this.expenseService.updateExpense(id, request).subscribe({
      next: () => {
        this.saving = false;
        this.showForm = false;
        this.editingId = null;
        this.successMessage = 'Expense updated successfully.';
        this.loadData();
      },
      error: error => {
        this.saving = false;
        this.errorMessage =
          error.userMessage || 'Unable to update expense.';
      }
    });

  } else {
    // CREATE EXPENSE
    this.expenseService.createExpense(request).subscribe({
      next: () => {
        this.saving = false;
        this.showForm = false;
        this.successMessage = 'Expense created successfully.';
        this.loadData();
      },
      error: error => {
        this.saving = false;
        this.errorMessage =
          error.userMessage || 'Unable to create expense.';
      }
    });
  }
}


  deleteExpense(expense: ExpenseDto): void {
    if (!confirm(`Delete expense "${expense.title}"?`))
      return;

    this.expenseService.deleteExpense(expense.id).subscribe({
      next: () => {
        this.successMessage = 'Expense deleted successfully.';
        this.loadData();
      },
      error: error => {
        this.errorMessage =
          error.userMessage || 'Unable to delete expense.';
      }
    });
  }

  getTotalAmount(): number {
    return this.form.amount + this.form.taxAmount;
  }

  getCategoryName(category: number): string {
    return this.categories.find(x => x.id === category)?.name ?? 'Other';
  }

  getPaymentName(method: number): string {
    return this.paymentMethods.find(x => x.id === method)?.name ?? 'Other';
  }

  getStatusName(status: number): string {
    return this.statuses.find(x => x.id === status)?.name ?? 'Unknown';
  }

  getStatusClass(status: number): string {
    switch (status) {
      case ExpenseStatus.Paid:
        return 'paid';
      case ExpenseStatus.Pending:
        return 'pending';
      case ExpenseStatus.Cancelled:
        return 'cancelled';
      default:
        return '';
    }
  }
}
