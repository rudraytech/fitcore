using FitCore.Application.Features.Reports.DTOs;
using MediatR;

namespace FitCore.Application.Features.Reports.Queries
{
    public record GetFinancialReportQuery(
        Guid? GymId,
        Guid? BranchId,
        DateTime? FromUtc,
        DateTime? ToUtc
    ) : IRequest<FinancialReportDto>;
}
