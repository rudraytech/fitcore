using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");

            builder.Property(x => x.ReceiptNumber)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(x => x.ReceiptNumber)
                .IsUnique();

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.Property(x => x.TaxAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.Currency)
                .HasMaxLength(3)
                .IsRequired();

            builder.Property(x => x.RefundAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.TransactionReference)
                .HasMaxLength(150);

            builder.Property(x => x.GatewayOrderId)
                .HasMaxLength(150);

            builder.Property(x => x.GatewayPaymentId)
                .HasMaxLength(150);

            builder.Property(x => x.Notes)
                .HasMaxLength(1000);

            builder.Property(x => x.RefundReference)
                .HasMaxLength(150);

            builder.HasOne(x => x.Member)
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Gym)
                .WithMany()
                .HasForeignKey(x => x.GymId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Branch)
                .WithMany()
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.GymId,
                x.BranchId,
                x.MemberId,
                x.PaymentDateUtc
            });
        }
    }
}
