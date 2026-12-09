using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Enquiries.DTOs;
using FitCore.Application.Features.Enquiries.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Enquiries.Handlers
{
    public class GetEnquiriesHandler : IRequestHandler<GetEnquiriesQuery, List<EnquiryDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetEnquiriesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EnquiryDto>> Handle(GetEnquiriesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Enquiries.AsNoTracking();

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId.Value);

            return await query
                .OrderByDescending(x => x.EnquiryDate)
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
                .ToListAsync(cancellationToken);
        }
    }
}
