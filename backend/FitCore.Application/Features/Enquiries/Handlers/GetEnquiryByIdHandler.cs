using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Enquiries.DTOs;
using FitCore.Application.Features.Enquiries.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Enquiries.Handlers
{
    public class GetEnquiryByIdHandler : IRequestHandler<GetEnquiryByIdQuery, EnquiryDto?>
    {
        private readonly IApplicationDbContext _context;

        public GetEnquiryByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EnquiryDto?> Handle(GetEnquiryByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Enquiries
            .AsNoTracking()
            .Where(x => x.ID == request.ID)
            .Select(x => new EnquiryDto
            {
                ID = x.ID,
                EnquiryNumber = x.EnquiryNumber,
                Name = x.Name,
                MobileNumber = x.MobileNumber,
                Email = x.Email,
                GymId = x.GymId,
                BranchId = x.BranchId,
                MembershipPlan = x.MembershipPlan,
                EnquirySource = x.EnquirySource,
                EnquiryDate = x.EnquiryDate,
                FollowUpDate = x.FollowUpDate,
                Status = x.Status,
                Remarks = x.Remarks,
                MemberId = x.MemberId,
                ConvertedAt = x.ConvertedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
