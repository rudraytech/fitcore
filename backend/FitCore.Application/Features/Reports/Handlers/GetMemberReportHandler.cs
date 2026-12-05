using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Reports.DTOs;
using FitCore.Application.Features.Reports.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Reports.Handlers
{
    public class GetMemberReportHandler : IRequestHandler<GetMemberReportQuery, MemberReportDto>
    {
        private readonly IApplicationDbContext _context;

        public GetMemberReportHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MemberReportDto> Handle(GetMemberReportQuery request, CancellationToken cancellationToken)
        {
            var members = _context.Members.AsNoTracking();

            if (request.GymId.HasValue)
                members = members.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                members = members.Where(x => x.BranchId == request.BranchId.Value);

            if (request.FromUtc.HasValue)
                members = members.Where(
                    x => x.JoiningDateUtc >= request.FromUtc.Value);

            if (request.ToUtc.HasValue)
            {
                var toExclusive = request.ToUtc.Value.Date.AddDays(1);
                members = members.Where(x => x.JoiningDateUtc < toExclusive);
            }

            var total = await members.CountAsync(cancellationToken);

            var active = await members.CountAsync(
                x => x.IsActive, cancellationToken);

            var monthlyData = await members
                .GroupBy(x => new
                {
                    x.JoiningDateUtc.Year,
                    x.JoiningDateUtc.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Count = g.Count()
                })
                .ToListAsync(cancellationToken);

            return new MemberReportDto
            {
                TotalMembers = total,
                ActiveMembers = active,
                InactiveMembers = total - active,

                NewMembers = total,

                MonthlyRegistrations = monthlyData
                    .OrderBy(x => x.Year)
                    .ThenBy(x => x.Month)
                    .Select(x => new MonthlyReportItemDto
                    {
                        Month = new DateTime(
                            x.Year, x.Month, 1).ToString("MMM yyyy"),
                        Amount = x.Count
                    })
                    .ToList()
            };
        }
    }
}
