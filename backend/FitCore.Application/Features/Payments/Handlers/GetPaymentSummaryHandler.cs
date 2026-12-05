using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Payments.DTOs;
using FitCore.Application.Features.Payments.Queries;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Payments.Handlers
{
    public class GetPaymentSummaryHandler : IRequestHandler<GetPaymentSummaryQuery, PaymentSummaryDto>
    {
        private readonly IApplicationDbContext _context;

        public GetPaymentSummaryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PaymentSummaryDto> Handle(GetPaymentSummaryQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Payments.AsNoTracking().AsQueryable();

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId.Value);

            if (request.FromDate.HasValue)
                query = query.Where(x => x.PaymentDateUtc >= request.FromDate.Value);

            if (request.ToDate.HasValue)
            {
                var toDateExclusive = request.ToDate.Value.Date.AddDays(1);
                query = query.Where(x => x.PaymentDateUtc < toDateExclusive);
            }

            var payments = await query.ToListAsync(cancellationToken);

            var paid = payments.Where(x =>
                x.Status == PaymentStatus.Paid ||
                x.Status == PaymentStatus.PartiallyRefunded ||
                x.Status == PaymentStatus.Refunded).ToList();

            var totalCollected = paid.Sum(x => x.TotalAmount);
            var totalRefunded = payments.Sum(x => x.RefundAmount);

            return new PaymentSummaryDto
            {
                TotalCollected = totalCollected,
                TotalRefunded = totalRefunded ?? 0m,
                NetCollection = (totalCollected - totalRefunded) ?? 0m,
                PendingAmount = payments.Where(x => x.Status == PaymentStatus.Pending).Sum(x => x.TotalAmount),

                TotalTransactions = payments.Count,
                PaidTransactions = paid.Count,
                PendingTransactions = payments.Count(x => x.Status == PaymentStatus.Pending),
                RefundedTransactions = payments.Count(x => x.Status == PaymentStatus.Refunded || x.Status == PaymentStatus.PartiallyRefunded)
            };

        }
    }
}
