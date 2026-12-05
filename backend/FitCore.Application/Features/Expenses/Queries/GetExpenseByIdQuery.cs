using FitCore.Application.Features.Expenses.DTOs;
using MediatR;

namespace FitCore.Application.Features.Expenses.Queries
{
    public record GetExpenseByIdQuery(
        Guid Id,
        Guid GymId,
        Guid BranchId
    ) : IRequest<ExpenseDto>;
}
