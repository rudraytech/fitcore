using MediatR;

namespace FitCore.Application.Features.Payments.Commands
{
    public record RefundPaymentCommand(
        Guid PaymentId,
        decimal RefundAmount,
        string? RefundReference,
        string? Reason,
        Guid? GymId,
        Guid? BranchId
    ) : IRequest<bool>;
}
