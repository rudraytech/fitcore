using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Enquiries.Commands;
using FitCore.Domain.Entities;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Enquiries.Handlers
{
    public class CreateEnquiryHandler : IRequestHandler<CreateEnquiryCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateEnquiryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateEnquiryCommand request, CancellationToken cancellationToken)
        {
            var branch = await _context.Branches
            .FirstOrDefaultAsync(
                x => x.ID == request.BranchId,
                cancellationToken);

            if (branch == null)
                throw new InvalidOperationException(
                    "Selected branch does not belong to the Gym Group.");

            var enquiry = new Enquiry
            {
                EnquiryNumber = $"ENQ-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                GymId = branch.GymId,
                BranchId = request.BranchId,
                Name = request.Name.Trim(),
                MobileNumber = request.MobileNumber.Trim(),
                Email = request.Email?.Trim(),
                MembershipPlan = request.MembershipPlan,
                EnquirySource = request.EnquirySource,
                EnquiryDate = DateTime.UtcNow,
                FollowUpDate = request.FollowUpDate,
                Remarks = request.Remarks,
                Status = EnquiryStatus.New
            };

            _context.Enquiries.Add(enquiry);

            await _context.SaveChangesAsync(cancellationToken);

            return enquiry.ID;
        }
    }
}
