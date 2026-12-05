using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Reports.DTOs;
using FitCore.Application.Features.Reports.Queries;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Reports.Handlers
{
    public class GetFinancialReportHandler : IRequestHandler<GetFinancialReportQuery, FinancialReportDto>
    {
        private readonly IApplicationDbContext _context;

        public GetFinancialReportHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<FinancialReportDto> Handle(GetFinancialReportQuery request, CancellationToken cancellationToken)
        {
            var payments = _context.Payments.AsNoTracking();
            var expenses = _context.Expenses.AsNoTracking();

            if (request.GymId.HasValue)
            {
                payments = payments.Where(x => x.GymId == request.GymId.Value);
                expenses = expenses.Where(x => x.GymId == request.GymId.Value);
            }

            if (request.BranchId.HasValue)
            {
                payments = payments.Where(x => x.BranchId == request.BranchId.Value);
                expenses = expenses.Where(x => x.BranchId == request.BranchId.Value);
            }

            if (request.FromUtc.HasValue)
            {
                payments = payments.Where(
                    x => x.PaymentDateUtc >= request.FromUtc.Value);

                expenses = expenses.Where(
                    x => x.ExpenseDateUtc >= request.FromUtc.Value);
            }

            if (request.ToUtc.HasValue)
            {
                var toExclusive = request.ToUtc.Value.Date.AddDays(1);

                payments = payments.Where(
                    x => x.PaymentDateUtc < toExclusive);

                expenses = expenses.Where(
                    x => x.ExpenseDateUtc < toExclusive);
            }

            var totalPayments = await payments.CountAsync(cancellationToken);

            var successfulPayments = await payments.CountAsync(
                x => x.Status == PaymentStatus.Paid ||
                     x.Status == PaymentStatus.PartiallyRefunded ||
                     x.Status == PaymentStatus.Refunded,
                cancellationToken);

            var refundedPayments = await payments.CountAsync(
                x => x.Status == PaymentStatus.Refunded ||
                     x.Status == PaymentStatus.PartiallyRefunded,
                cancellationToken);

            var collection = await payments
                .Where(x => x.Status == PaymentStatus.Paid ||
                            x.Status == PaymentStatus.PartiallyRefunded ||
                            x.Status == PaymentStatus.Refunded)
                .SumAsync(x => (decimal?)x.TotalAmount, cancellationToken) ?? 0m;

            var refunds = await payments
                .Where(x => x.Status == PaymentStatus.Paid ||
                            x.Status == PaymentStatus.PartiallyRefunded ||
                            x.Status == PaymentStatus.Refunded)
                .SumAsync(x => (decimal?)x.RefundAmount, cancellationToken) ?? 0m;

            var paidExpenses = await expenses
                .Where(x => x.Status == ExpenseStatus.Paid)
                .SumAsync(x => (decimal?)x.TotalAmount, cancellationToken) ?? 0m;

            var pendingExpenses = await expenses
                .Where(x => x.Status == ExpenseStatus.Pending)
                .SumAsync(x => (decimal?)x.TotalAmount, cancellationToken) ?? 0m;

            var monthlyCollectionData = await payments
                .Where(x => x.Status == PaymentStatus.Paid ||
                            x.Status == PaymentStatus.PartiallyRefunded ||
                            x.Status == PaymentStatus.Refunded)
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
                .Where(x => x.Status == ExpenseStatus.Paid)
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

            var monthlyCollection = monthlyCollectionData
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .Select(x => new MonthlyReportItemDto
                {
                    Month = new DateTime(x.Year, x.Month, 1).ToString("MMM yyyy"),
                    Amount = x.Amount
                })
                .ToList();

            var monthlyExpense = monthlyExpenseData
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .Select(x => new MonthlyReportItemDto
                {
                    Month = new DateTime(x.Year, x.Month, 1).ToString("MMM yyyy"),
                    Amount = x.Amount
                })
                .ToList();

            var netCollection = collection - refunds;

            return new FinancialReportDto
            {
                TotalPayments = totalPayments,
                SuccessfulPayments = successfulPayments,
                RefundedPayments = refundedPayments,

                TotalCollection = collection,
                TotalRefunds = refunds,
                NetCollection = netCollection,

                PaidExpenses = paidExpenses,
                PendingExpenses = pendingExpenses,
                TotalExpenses = paidExpenses + pendingExpenses,

                NetProfit = netCollection - paidExpenses,

                MonthlyCollection = monthlyCollection,
                MonthlyExpense = monthlyExpense
            };
        }
    }
}
