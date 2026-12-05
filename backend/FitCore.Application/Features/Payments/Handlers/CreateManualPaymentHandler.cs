using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Payments.Commands;
using FitCore.Domain.Entities;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Payments.Handlers
{
    public class CreateManualPaymentHandler : IRequestHandler<CreateManualPaymentCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateManualPaymentHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateManualPaymentCommand request, CancellationToken cancellationToken)
        {
            if (request.Amount <= 0)
                throw new InvalidOperationException("Payment amount must be greater than zero.");

            if (request.TaxAmount < 0)
                throw new InvalidOperationException("Tax amount cannot be negative.");

            if (!Enum.IsDefined(typeof(PaymentMethod), request.PaymentMethod))
                throw new InvalidOperationException("Invalid payment method.");

            var member = await _context.Members
                .FirstOrDefaultAsync(x =>
                    x.ID == request.MemberId &&
                    x.IsActive &&
                    x.GymId == request.GymId &&
                    x.BranchId == request.BranchId,
                    cancellationToken);

            if (member == null)
                throw new InvalidOperationException("Member not found in the selected gym and branch.");

            var amount = decimal.Round(request.Amount, 2);
            var tax = decimal.Round(request.TaxAmount ?? 0, 2);

            var payment = new Payment
            {
                GymId = member.GymId,
                BranchId = member.BranchId,
                MemberId = member.ID,
                MembershipPlanId = request.MembershipPlanId,

                ReceiptNumber = GenerateReceiptNumber(),
                Amount = amount,
                TaxAmount = tax,
                TotalAmount = amount + tax,
                RefundAmount = 0,

                Currency = "INR",
                PaymentMethod = (PaymentMethod)request.PaymentMethod,
                PaymentType = PaymentType.Manual,
                Status = PaymentStatus.Paid,

                PaymentDateUtc = request.PaymentDateUtc ?? DateTime.UtcNow,
                TransactionReference = request.TransactionReference,
                Notes = request.Notes
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync(cancellationToken);

            return payment.ID;
        }

        private static string GenerateReceiptNumber()
        {
            return $"FC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..22].ToUpperInvariant();
        }
    }
}
