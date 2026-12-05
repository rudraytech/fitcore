using FitCore.Application.Features.Expenses.DTOs;
using MediatR;

namespace FitCore.Application.Features.Expenses.Queries
{
    public record GetExpenseSummaryQuery(
        Guid GymId,
        Guid BranchId
    ) : IRequest<ExpenseSummaryDto>;
}
