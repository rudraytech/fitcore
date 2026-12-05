using MediatR;

namespace FitCore.Application.Features.Payments.Commands
{
    public record CancelPaymentCommand(
        Guid PaymentId,
        Guid? GymId,
        Guid? BranchId
    ) : IRequest<bool>;
}
