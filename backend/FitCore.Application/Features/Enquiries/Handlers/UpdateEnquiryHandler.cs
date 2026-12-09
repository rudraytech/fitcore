using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Enquiries.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Enquiries.Handlers
{
    public class UpdateEnquiryHandler : IRequestHandler<UpdateEnquiryCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public UpdateEnquiryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateEnquiryCommand request, CancellationToken cancellationToken)
        {
            var enquiry = await _context.Enquiries
            .FirstOrDefaultAsync(
                x => x.ID == request.ID,
                cancellationToken);

            if (enquiry == null)
                return false;

            if (enquiry.Status == Domain.Enums.EnquiryStatus.Converted)
                throw new InvalidOperationException(
                    "A converted enquiry cannot be edited.");

            var branch = await _context.Branches
                .FirstOrDefaultAsync(
                    x => x.ID == request.BranchId &&
                         x.GymId == enquiry.GymId,
                    cancellationToken);

            if (branch == null)
                throw new InvalidOperationException(
                    "Selected branch does not belong to this Gym Group.");

            enquiry.BranchId = request.BranchId;
            enquiry.Name = request.Name.Trim();
            enquiry.MobileNumber = request.MobileNumber.Trim();
            enquiry.Email = request.Email?.Trim();
            enquiry.MembershipPlan = request.MembershipPlan;
            enquiry.EnquirySource = request.EnquirySource;
            enquiry.FollowUpDate = request.FollowUpDate;
            enquiry.Status = request.Status;
            enquiry.Remarks = request.Remarks;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
