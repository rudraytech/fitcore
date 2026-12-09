using FitCore.Domain.Enums;
using MediatR;

namespace FitCore.Application.Features.Enquiries.Commands
{
    public record UpdateEnquiryCommand(
        Guid ID,
        Guid BranchId,
        string Name,
        string MobileNumber,
        string? Email,
        string? MembershipPlan,
        string EnquirySource,
        DateTime? FollowUpDate,
        EnquiryStatus Status,
        string? Remarks
    ) : IRequest<bool>;
}
