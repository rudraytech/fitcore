using FitCore.Application.Features.Expenses.DTOs;
using FitCore.Domain.Enums;
using MediatR;

namespace FitCore.Application.Features.Expenses.Queries
{
    public record GetExpensesQuery(
        Guid GymId,
        Guid BranchId,
        DateTime? FromDate,
        DateTime? ToDate,
        ExpenseCategory? Category,
        ExpenseStatus? Status,
        string? Search,
        int PageNumber = 1,
        int PageSize = 20
    ) : IRequest<List<ExpenseDto>>;
}
