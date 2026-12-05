using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Expenses.DTOs;
using FitCore.Application.Features.Expenses.Queries;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Expenses.Handlers
{
    public class GetExpenseSummaryHandler : IRequestHandler<GetExpenseSummaryQuery, ExpenseSummaryDto>
    {
        private readonly IApplicationDbContext _context;

        public GetExpenseSummaryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ExpenseSummaryDto> Handle(GetExpenseSummaryQuery request, CancellationToken cancellationToken)
        {
            var expenses = _context.Expenses.AsNoTracking().Where(x => x.GymId == request.GymId && x.BranchId == request.BranchId);

            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var nextMonth = monthStart.AddMonths(1);

            return await expenses.GroupBy(x => 1).Select(g => new ExpenseSummaryDto
            {
                TotalExpenses = g.Where(x => x.Status != ExpenseStatus.Cancelled).Sum(x => (decimal?)x.TotalAmount) ?? 0,

                PaidExpenses = g.Where(x => x.Status == ExpenseStatus.Paid).Sum(x => (decimal?)x.TotalAmount) ?? 0,

                PendingExpenses = g.Where(x => x.Status == ExpenseStatus.Pending).Sum(x => (decimal?)x.TotalAmount) ?? 0,

                CancelledExpenses = g.Where(x => x.Status == ExpenseStatus.Cancelled).Sum(x => (decimal?)x.TotalAmount) ?? 0,

                TotalCount = g.Count(),

                PaidCount = g.Count(x => x.Status == ExpenseStatus.Paid),

                PendingCount = g.Count(x => x.Status == ExpenseStatus.Pending),

                CurrentMonthExpenses = g.Where(x => x.ExpenseDateUtc >= monthStart && x.ExpenseDateUtc < nextMonth && x.Status != ExpenseStatus.Cancelled).Sum(x => (decimal?)x.TotalAmount) ?? 0
            }).FirstOrDefaultAsync(cancellationToken) ?? new ExpenseSummaryDto();
        }
    }
}
