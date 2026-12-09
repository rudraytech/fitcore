using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Enquiries.DTOs;
using FitCore.Application.Features.Enquiries.Queries;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Enquiries.Handlers
{
    public class GetEnquiryDashboardHandler : IRequestHandler<GetEnquiryDashboardQuery, EnquiryDashboardDto>
    {
        private readonly IApplicationDbContext _context;

        public GetEnquiryDashboardHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EnquiryDashboardDto> Handle(GetEnquiryDashboardQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Enquiries.AsNoTracking();

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId.Value);

            return new EnquiryDashboardDto(
                await query.CountAsync(cancellationToken),
                await query.CountAsync(x => x.Status == EnquiryStatus.New, cancellationToken),
                await query.CountAsync(x => x.Status == EnquiryStatus.Contacted, cancellationToken),
                await query.CountAsync(x => x.Status == EnquiryStatus.FollowUp, cancellationToken),
                await query.CountAsync(x => x.Status == EnquiryStatus.Converted, cancellationToken),
                await query.CountAsync(x => x.Status == EnquiryStatus.Lost, cancellationToken)
            );
        }
    }
}
