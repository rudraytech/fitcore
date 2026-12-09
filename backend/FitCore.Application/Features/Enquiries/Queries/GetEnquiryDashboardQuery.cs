using FitCore.Application.Features.Dashboard.DTOs;
using FitCore.Application.Features.Enquiries.DTOs;
using MediatR;

namespace FitCore.Application.Features.Enquiries.Queries
{
    public record GetEnquiryDashboardQuery(Guid? GymId, Guid? BranchId) : IRequest<EnquiryDashboardDto>;
}
