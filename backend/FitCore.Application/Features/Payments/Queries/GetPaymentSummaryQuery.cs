using FitCore.Application.Features.Payments.DTOs;
using MediatR;

namespace FitCore.Application.Features.Payments.Queries
{
    public record GetPaymentSummaryQuery(
        DateTime? FromDate,
        DateTime? ToDate,
        Guid? GymId,
        Guid? BranchId
    ) : IRequest<PaymentSummaryDto>;
}
