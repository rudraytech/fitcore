using MediatR;

namespace FitCore.Application.Features.Enquiries.Commands
{
    public record CreateEnquiryCommand(
        Guid GymId,
        Guid BranchId,
        string Name,
        string MobileNumber,
        string? Email,
        string? MembershipPlan,
        string EnquirySource,
        DateTime? FollowUpDate,
        string? Remarks
    ) : IRequest<Guid>;
}
