using FitCore.Application.Features.Payments.DTOs;
using MediatR;

namespace FitCore.Application.Features.Payments.Queries
{
    public record GetPaymentByIdQuery(
        Guid Id,
        Guid? GymId,
        Guid? BranchId
    ) : IRequest<PaymentDto?>;
}
