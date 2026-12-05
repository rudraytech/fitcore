using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Reports.DTOs;
using FitCore.Application.Features.Reports.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Reports.Handlers
{
    public class GetAttendanceReportHandler : IRequestHandler<GetAttendanceReportQuery, AttendanceReportDto>
    {
        private readonly IApplicationDbContext _context;

        public GetAttendanceReportHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AttendanceReportDto> Handle(GetAttendanceReportQuery request, CancellationToken cancellationToken)
        {
            var today = DateTime.UtcNow.Date;

            var attendance = _context.MemberAttendances.AsNoTracking();

            if (request.GymId.HasValue)
                attendance = attendance.Where(
                    x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                attendance = attendance.Where(
                    x => x.BranchId == request.BranchId.Value);

            if (request.FromUtc.HasValue)
                attendance = attendance.Where(
                    x => x.AttendanceDate >= request.FromUtc.Value);

            if (request.ToUtc.HasValue)
            {
                var toExclusive = request.ToUtc.Value.Date.AddDays(1);
                attendance = attendance.Where(
                    x => x.AttendanceDate < toExclusive);
            }

            var totalVisits = await attendance.CountAsync(cancellationToken);

            var uniqueMembers = await attendance
                .Select(x => x.MemberId)
                .Distinct()
                .CountAsync(cancellationToken);

            var todayVisits = await attendance.CountAsync(
                x => x.AttendanceDate >= today &&
                     x.AttendanceDate < today.AddDays(1),
                cancellationToken);

            var dailyData = await attendance
                .GroupBy(x => x.AttendanceDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count()
                })
                .ToListAsync(cancellationToken);

            var monthlyData = await attendance
                .GroupBy(x => new
                {
                    x.AttendanceDate.Year,
                    x.AttendanceDate.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Count = g.Count()
                })
                .ToListAsync(cancellationToken);

            return new AttendanceReportDto
            {
                TotalVisits = totalVisits,
                UniqueMembers = uniqueMembers,
                TodayVisits = todayVisits,

                AverageVisitsPerDay = dailyData.Count == 0
                    ? 0
                    : Math.Round(
                        (decimal)dailyData.Sum(x => x.Count) / dailyData.Count,
                        2),

                MonthlyAttendance = monthlyData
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
