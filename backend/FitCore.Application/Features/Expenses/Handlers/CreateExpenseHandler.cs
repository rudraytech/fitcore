using FitCore.Application.Common.Exceptions;
using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Expenses.Commands;
using FitCore.Domain.Entities;
using MediatR;

namespace FitCore.Application.Features.Expenses.Handlers
{
    public class CreateExpenseHandler : IRequestHandler<CreateExpenseCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateExpenseHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
        {
            if (request.GymId == Guid.Empty ||
            request.BranchId == Guid.Empty)
            {
                throw new BusinessValidationException("Gym and branch are required.");
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new BusinessValidationException("Expense title is required.");
            }

            if (request.Amount <= 0)
            {
                throw new BusinessValidationException("Expense amount must be greater than zero.");
            }

            if (request.TaxAmount < 0)
            {
                throw new BusinessValidationException("Tax amount cannot be negative.");
            }

            if (!Enum.IsDefined(typeof(Domain.Enums.ExpenseCategory), request.Category) ||
                !Enum.IsDefined(typeof(Domain.Enums.ExpensePaymentMethod), request.PaymentMethod) ||
                !Enum.IsDefined(typeof(Domain.Enums.ExpenseStatus), request.Status))
            {
                throw new BusinessValidationException("Invalid expense category, payment method or status.");
            }

            var totalAmount = request.Amount + request.TaxAmount;

            var expense = new Expense
            {
                ID = Guid.NewGuid(),
                GymId = request.GymId,
                BranchId = request.BranchId,

                ExpenseNumber = GenerateExpenseNumber(),

                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),

                Category = request.Category,

                Amount = request.Amount,
                TaxAmount = request.TaxAmount,
                TotalAmount = totalAmount,

                ExpenseDateUtc = request.ExpenseDateUtc,

                PaymentMethod = request.PaymentMethod,
                Status = request.Status,

                VendorName = request.VendorName?.Trim(),
                InvoiceNumber = request.InvoiceNumber?.Trim(),
                TransactionReference = request.TransactionReference?.Trim(),

                PaidAtUtc = request.Status == Domain.Enums.ExpenseStatus.Paid
                    ? DateTime.UtcNow
                    : null,

                Notes = request.Notes?.Trim()
            };

            _context.Expenses.Add(expense);

            await _context.SaveChangesAsync(cancellationToken);

            return expense.ID;
        }
        private static string GenerateExpenseNumber()
        {
            return $"EXP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"
                [..24]
                .ToUpperInvariant();
        }
    }
}
