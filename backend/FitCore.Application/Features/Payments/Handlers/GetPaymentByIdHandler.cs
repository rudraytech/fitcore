using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Payments.DTOs;
using FitCore.Application.Features.Payments.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Payments.Handlers
{
    public class GetPaymentByIdHandler : IRequestHandler<GetPaymentByIdQuery, PaymentDto?>
    {
        private readonly IApplicationDbContext _context;

        public GetPaymentByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PaymentDto?> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Payments.AsNoTracking().Include(x => x.Member).Where(x => x.ID == request.Id);

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId.Value);

            return await query.Select(x => new PaymentDto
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
            }).FirstOrDefaultAsync(cancellationToken);
        }
    }
}
