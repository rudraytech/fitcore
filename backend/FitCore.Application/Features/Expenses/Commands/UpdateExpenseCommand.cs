using FitCore.Domain.Enums;
using MediatR;

namespace FitCore.Application.Features.Expenses.Commands
{
    public record UpdateExpenseCommand(
        Guid Id,
        Guid GymId,
        Guid BranchId,
        string Title,
        string? Description,
        ExpenseCategory Category,
        decimal Amount,
        decimal TaxAmount,
        DateTime ExpenseDateUtc,
        ExpensePaymentMethod PaymentMethod,
        ExpenseStatus Status,
        string? VendorName,
        string? InvoiceNumber,
        string? TransactionReference,
        string? Notes
    ) : IRequest<bool>;
}
