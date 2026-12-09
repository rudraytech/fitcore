using FitCore.Application.Features.Enquiries.DTOs;
using MediatR;

namespace FitCore.Application.Features.Enquiries.Queries
{
    public record GetEnquiriesQuery(
        Guid? GymId,
        Guid? BranchId,
        bool IncludeInactive = false
    ) : IRequest<List<EnquiryDto>>;
}
