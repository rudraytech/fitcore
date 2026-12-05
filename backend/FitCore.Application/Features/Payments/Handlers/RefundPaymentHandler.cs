using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Payments.Commands;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Payments.Handlers
{
    public class RefundPaymentHandler : IRequestHandler<RefundPaymentCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public RefundPaymentHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(RefundPaymentCommand request, CancellationToken cancellationToken)
        {
            if (request.RefundAmount <= 0)
                throw new InvalidOperationException("Refund amount must be greater than zero.");

            var query = _context.Payments.Where(x => x.ID == request.PaymentId);

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId.Value);

            var payment = await query.FirstOrDefaultAsync(cancellationToken);

            if (payment == null)
                throw new InvalidOperationException("Payment not found.");

            if (payment.Status != PaymentStatus.Paid && payment.Status != PaymentStatus.PartiallyRefunded)
            {
                throw new InvalidOperationException(
                    "Only paid payments can be refunded.");
            }

            var remainingAmount = payment.TotalAmount - payment.RefundAmount;
            var refundAmount = decimal.Round(request.RefundAmount, 2);

            if (refundAmount > remainingAmount)
                throw new InvalidOperationException("Refund amount cannot exceed the remaining paid amount.");

            payment.RefundAmount += refundAmount;

            payment.Status = payment.RefundAmount >= payment.TotalAmount ? PaymentStatus.Refunded : PaymentStatus.PartiallyRefunded;

            payment.RefundedAtUtc = DateTime.UtcNow;
            payment.RefundReference = request.RefundReference;

            if (!string.IsNullOrWhiteSpace(request.Reason))
            {
                payment.Notes = string.IsNullOrWhiteSpace(payment.Notes) ? $"Refund: {request.Reason}" : $"{payment.Notes}\nRefund: {request.Reason}";
            }

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
