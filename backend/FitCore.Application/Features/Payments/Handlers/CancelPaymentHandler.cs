using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Payments.Commands;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Payments.Handlers
{
    public class CancelPaymentHandler : IRequestHandler<CancelPaymentCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public CancelPaymentHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(CancelPaymentCommand request, CancellationToken cancellationToken)
        {
            var query = _context.Payments.Where(x => x.ID == request.PaymentId);

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId.Value);

            var payment = await query.FirstOrDefaultAsync(cancellationToken);

            if (payment == null)
                throw new InvalidOperationException("Payment not found.");

            if (payment.Status != PaymentStatus.Pending)
            {
                throw new InvalidOperationException("Only pending payments can be cancelled. Use the refund operation for paid payments.");
            }

            payment.Status = PaymentStatus.Cancelled;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
