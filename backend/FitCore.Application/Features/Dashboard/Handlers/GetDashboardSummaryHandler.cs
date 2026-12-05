using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Dashboard.DTOs;
using FitCore.Application.Features.Dashboard.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Dashboard.Handlers
{
    public class GetDashboardSummaryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
    {
        private readonly IApplicationDbContext _context;

        public GetDashboardSummaryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
        {
            var membersQuery = _context.Members.AsNoTracking();
            var employeesQuery = _context.Employees.AsNoTracking();
            var branchesQuery = _context.Branches.AsNoTracking();

            if (request.GymId.HasValue)
            {
                membersQuery = membersQuery.Where(
                    x => x.GymId == request.GymId.Value);

                employeesQuery = employeesQuery.Where(
                    x => x.GymId == request.GymId.Value);

                branchesQuery = branchesQuery.Where(
                    x => x.GymId == request.GymId.Value);
            }

            if (request.BranchId.HasValue)
            {
                membersQuery = membersQuery.Where(
                    x => x.BranchId == request.BranchId.Value);

                employeesQuery = employeesQuery.Where(
                    x => x.BranchId == request.BranchId.Value);

                branchesQuery = branchesQuery.Where(
                    x => x.ID == request.BranchId.Value);
            }

            var totalMembers = await membersQuery.CountAsync(cancellationToken);

            var activeMembers = await membersQuery
                .CountAsync(x => x.IsActive, cancellationToken);

            var totalEmployees = await employeesQuery
                .CountAsync(x => x.IsActive, cancellationToken);

            var totalBranches = await branchesQuery
                .CountAsync(cancellationToken);

            var recentMembers = await membersQuery
                .OrderByDescending(x => x.JoiningDateUtc)
                .Take(5)
                .Select(x => new RecentMemberDto
                {
                    Id = x.ID,
                    MemberCode = x.MemberNumber,
                    FullName = x.FirstName + " " + x.LastName,
                    Phone = x.PhoneNumber,
                    JoiningDate = x.JoiningDateUtc,
                    IsActive = x.IsActive
                })
                .ToListAsync(cancellationToken);

            var growthStart = new DateTime(
                DateTime.UtcNow.Year,
                DateTime.UtcNow.Month,
                1).AddMonths(-5);

            var monthlyRows = await membersQuery
                .Where(x => x.JoiningDateUtc >= growthStart)
                .Select(x => x.JoiningDateUtc)
                .ToListAsync(cancellationToken);

            var memberGrowth = Enumerable.Range(0, 6)
                .Select(offset =>
                {
                    var month = growthStart.AddMonths(offset);

                    return new MonthlyMemberCountDto
                    {
                        Month = month.ToString("MMM"),
                        Count = monthlyRows.Count(date =>
                            date.Year == month.Year &&
                            date.Month == month.Month)
                    };
                })
                .ToList();

            return new DashboardSummaryDto
            {
                TotalMembers = totalMembers,
                ActiveMembers = activeMembers,
                InactiveMembers = totalMembers - activeMembers,
                TotalEmployees = totalEmployees,
                TotalBranches = totalBranches,
                MemberGrowth = memberGrowth,
                RecentMembers = recentMembers
            };
        }
    }
}
