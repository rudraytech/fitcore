using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Enquiries.Commands;
using FitCore.Domain.Entities;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Enquiries.Handlers
{
    public class ConvertEnquiryHandler : IRequestHandler<ConvertEnquiryCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public ConvertEnquiryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Guid> Handle(ConvertEnquiryCommand request, CancellationToken cancellationToken)
        {
            var enquiry = await _context.Enquiries
            .FirstOrDefaultAsync(
                x => x.ID == request.EnquiryId,
                cancellationToken);

            if (enquiry == null)
                throw new KeyNotFoundException("Enquiry not found.");

            if (enquiry.Status == EnquiryStatus.Converted ||
                enquiry.MemberId.HasValue)
            {
                throw new InvalidOperationException(
                    "This enquiry has already been converted.");
            }

            var existingMember = await _context.Members
                .AnyAsync(
                    x => x.GymId == enquiry.GymId &&
                         x.PhoneNumber == enquiry.MobileNumber,
                    cancellationToken);

            if (existingMember)
            {
                throw new InvalidOperationException("A member with this mobile number already exists in this Gym Group.");
            }

            var nameParts = enquiry.Name.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

            var member = new Member
            {
                GymId = enquiry.GymId,
                BranchId = enquiry.BranchId,

                MemberNumber = $"MEM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",

                FirstName = nameParts[0],
                LastName = nameParts.Length > 1 ? nameParts[1] : string.Empty,

                Email = enquiry.Email,
                PhoneNumber = enquiry.MobileNumber,

                JoiningDateUtc = DateTime.UtcNow,
                IsActive = true
            };

            _context.Members.Add(member);

            enquiry.MemberId = member.ID;
            enquiry.Status = EnquiryStatus.Converted;
            enquiry.ConvertedAt = DateTime.UtcNow;
            enquiry.ConvertedBy = Guid.TryParse(_currentUser.UserId.ToString(), out var userId) ? userId : null;

            // One SaveChanges call: Member creation and enquiry update
            // are committed together by EF Core.
            await _context.SaveChangesAsync(cancellationToken);

            return member.ID;
        }
    }
}
