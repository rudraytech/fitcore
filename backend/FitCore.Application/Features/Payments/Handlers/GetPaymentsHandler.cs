using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Payments.DTOs;
using FitCore.Application.Features.Payments.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Payments.Handlers
{
    public class GetPaymentsHandler : IRequestHandler<GetPaymentsQuery, List<PaymentDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetPaymentsHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PaymentDto>> Handle(GetPaymentsQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Payments.AsNoTracking().Include(x => x.Member).AsQueryable();

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId.Value);

            if (request.MemberId.HasValue)
                query = query.Where(x => x.MemberId == request.MemberId.Value);

            if (request.FromDate.HasValue)
                query = query.Where(x => x.PaymentDateUtc >= request.FromDate.Value);

            if (request.ToDate.HasValue)
            {
                var toDateExclusive = request.ToDate.Value.Date.AddDays(1);
                query = query.Where(x => x.PaymentDateUtc < toDateExclusive);
            }

            if (request.PaymentMethod.HasValue)
                query = query.Where(x => (int)x.PaymentMethod == request.PaymentMethod.Value);

            if (request.Status.HasValue)
                query = query.Where(x => (int)x.Status == request.Status.Value);

            return await query.OrderByDescending(x => x.PaymentDateUtc).Select(x => new PaymentDto
            {
                Id = x.ID,
                MemberId = x.MemberId,
                MemberName = x.Member.FirstName + " " + x.Member.LastName,
                MemberNumber = x.Member.MemberNumber,

                ReceiptNumber = x.ReceiptNumber,
                Amount = x.Amount,
                TaxAmount = x.TaxAmount,
                TotalAmount = x.TotalAmount,
                RefundAmount = x.RefundAmount ?? 0m,

                Currency = x.Currency,
                PaymentMethod = (int)x.PaymentMethod,
                PaymentMethodName = x.PaymentMethod.ToString(),

                PaymentType = (int)x.PaymentType,
                Status = (int)x.Status,
                StatusName = x.Status.ToString(),

                PaymentDateUtc = x.PaymentDateUtc,
                TransactionReference = x.TransactionReference,
                Notes = x.Notes
            }).ToListAsync(cancellationToken);
        }
    }
}
