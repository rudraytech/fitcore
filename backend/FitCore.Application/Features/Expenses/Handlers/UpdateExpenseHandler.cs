using FitCore.Application.Common.Exceptions;
using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Expenses.Commands;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Expenses.Handlers
{
    public class UpdateExpenseHandler : IRequestHandler<UpdateExpenseCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public UpdateExpenseHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(x => x.ID == request.Id && x.GymId == request.GymId && x.BranchId == request.BranchId, cancellationToken);

            if (expense == null)
                throw new NotFoundException("Expense not found.");

            if (expense.Status == ExpenseStatus.Cancelled)
            {
                throw new BusinessRuleException("Cancelled expenses cannot be edited.");
            }

            if (request.Amount <= 0 || request.TaxAmount < 0)
            {
                throw new BusinessValidationException("Enter a valid expense amount and tax amount.");
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new BusinessValidationException("Expense title is required.");
            }

            if (!Enum.IsDefined(typeof(ExpenseCategory), request.Category) ||
                !Enum.IsDefined(typeof(ExpensePaymentMethod), request.PaymentMethod) ||
                !Enum.IsDefined(typeof(ExpenseStatus), request.Status))
            {
                throw new BusinessValidationException("Invalid expense category, payment method or status.");
            }

            expense.Title = request.Title.Trim();
            expense.Description = request.Description?.Trim();
            expense.Category = request.Category;

            expense.Amount = request.Amount;
            expense.TaxAmount = request.TaxAmount;
            expense.TotalAmount = request.Amount + request.TaxAmount;

            expense.ExpenseDateUtc = request.ExpenseDateUtc;
            expense.PaymentMethod = request.PaymentMethod;
            expense.Status = request.Status;

            expense.VendorName = request.VendorName?.Trim();
            expense.InvoiceNumber = request.InvoiceNumber?.Trim();
            expense.TransactionReference = request.TransactionReference?.Trim();
            expense.Notes = request.Notes?.Trim();

            if (request.Status == ExpenseStatus.Paid)
            {
                expense.PaidAtUtc ??= DateTime.UtcNow;
            }
            else
            {
                expense.PaidAtUtc = null;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
