using FitCore.Application.Features.Dashboard.DTOs;
using MediatR;

namespace FitCore.Application.Features.Dashboard.Queries
{
    public record GetDashboardSummaryQuery(Guid? GymId, Guid? BranchId) : IRequest<DashboardSummaryDto>;
}
