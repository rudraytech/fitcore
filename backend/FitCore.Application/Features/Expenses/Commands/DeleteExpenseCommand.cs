using MediatR;

namespace FitCore.Application.Features.Expenses.Commands
{
    public record DeleteExpenseCommand(
        Guid Id,
        Guid GymId,
        Guid BranchId
    ) : IRequest<bool>;
}
