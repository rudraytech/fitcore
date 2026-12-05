using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Reports.DTOs;
using FitCore.Application.Features.Reports.Queries;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Reports.Handlers
{
    public class GetDashboardReportHandler : IRequestHandler<GetDashboardReportQuery, DashboardReportDto>
    {
        private readonly IApplicationDbContext _context;

        public GetDashboardReportHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardReportDto> Handle(GetDashboardReportQuery request, CancellationToken cancellationToken)
        {
            var today = DateTime.UtcNow.Date;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var sixMonthStart = monthStart.AddMonths(-5);

            var members = _context.Members.AsNoTracking();

            var payments = _context.Payments.AsNoTracking()
                .Where(x =>
                    x.Status == PaymentStatus.Paid ||
                    x.Status == PaymentStatus.PartiallyRefunded ||
                    x.Status == PaymentStatus.Refunded);

            var expenses = _context.Expenses.AsNoTracking()
                .Where(x => x.Status != ExpenseStatus.Cancelled);

            var attendance = _context.MemberAttendances.AsNoTracking();

            var branches = _context.Branches.AsNoTracking();

            if (request.GymId.HasValue)
            {
                members = members.Where(x => x.GymId == request.GymId.Value);
                payments = payments.Where(x => x.GymId == request.GymId.Value);
                expenses = expenses.Where(x => x.GymId == request.GymId.Value);
                attendance = attendance.Where(x => x.GymId == request.GymId.Value);
                branches = branches.Where(x => x.GymId == request.GymId.Value);
            }

            if (request.BranchId.HasValue)
            {
                members = members.Where(x => x.BranchId == request.BranchId.Value);
                payments = payments.Where(x => x.BranchId == request.BranchId.Value);
                expenses = expenses.Where(x => x.BranchId == request.BranchId.Value);
                attendance = attendance.Where(x => x.BranchId == request.BranchId.Value);
                branches = branches.Where(x => x.ID == request.BranchId.Value);
            }

            var totalMembers = await members.CountAsync(cancellationToken);
            var activeMembers = await members.CountAsync(
                x => x.IsActive, cancellationToken);

            var totalRevenue = await payments.SumAsync(
                x => (decimal?)x.TotalAmount, cancellationToken) ?? 0m;

            var totalRefunds = await payments.SumAsync(
                x => (decimal?)x.RefundAmount, cancellationToken) ?? 0m;

            var paidExpenses = await expenses
                .Where(x => x.Status == ExpenseStatus.Paid)
                .SumAsync(x => (decimal?)x.TotalAmount, cancellationToken) ?? 0m;

            var pendingExpenses = await expenses
                .Where(x => x.Status == ExpenseStatus.Pending)
                .SumAsync(x => (decimal?)x.TotalAmount, cancellationToken) ?? 0m;

            var todayAttendance = await attendance.CountAsync(
                x => x.AttendanceDate >= today &&
                     x.AttendanceDate < today.AddDays(1),
                cancellationToken);

            var monthlyRevenueData = await payments
                .Where(x => x.PaymentDateUtc >= sixMonthStart)
                .GroupBy(x => new
                {
                    x.PaymentDateUtc.Year,
                    x.PaymentDateUtc.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Amount = g.Sum(x => x.TotalAmount)
                })
                .ToListAsync(cancellationToken);

            var monthlyExpenseData = await expenses
                .Where(x =>
                    x.Status == ExpenseStatus.Paid &&
                    x.ExpenseDateUtc >= sixMonthStart)
                .GroupBy(x => new
                {
                    x.ExpenseDateUtc.Year,
                    x.ExpenseDateUtc.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Amount = g.Sum(x => x.TotalAmount)
                })
                .ToListAsync(cancellationToken);

            var monthlyRevenue = Enumerable.Range(0, 6)
                .Select(i => sixMonthStart.AddMonths(i))
                .Select(date => new MonthlyReportItemDto
                {
                    Month = date.ToString("MMM yyyy"),
                    Amount = monthlyRevenueData
                        .Where(x => x.Year == date.Year && x.Month == date.Month)
                        .Sum(x => x.Amount)
                })
                .ToList();

            var monthlyExpenses = Enumerable.Range(0, 6)
                .Select(i => sixMonthStart.AddMonths(i))
                .Select(date => new MonthlyReportItemDto
                {
                    Month = date.ToString("MMM yyyy"),
                    Amount = monthlyExpenseData
                        .Where(x => x.Year == date.Year && x.Month == date.Month)
                        .Sum(x => x.Amount)
                })
                .ToList();

            var netRevenue = totalRevenue - totalRefunds;

            return new DashboardReportDto
            {
                TotalMembers = totalMembers,
                ActiveMembers = activeMembers,
                InactiveMembers = totalMembers - activeMembers,

                NewMembersThisMonth = await members.CountAsync(
                    x => x.JoiningDateUtc >= monthStart &&
                         x.JoiningDateUtc < monthStart.AddMonths(1),
                    cancellationToken),

                TotalRevenue = totalRevenue,
                TotalRefunds = totalRefunds,
                NetRevenue = netRevenue,

                TotalExpenses = paidExpenses + pendingExpenses,
                PaidExpenses = paidExpenses,
                PendingExpenses = pendingExpenses,
                NetProfit = netRevenue - paidExpenses,

                TodayAttendance = todayAttendance,
                TotalBranches = await branches.CountAsync(cancellationToken),

                MonthlyRevenue = monthlyRevenue,
                MonthlyExpenses = monthlyExpenses
            };
        }
    }
}
