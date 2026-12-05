using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.ToTable("Expenses");

            builder.HasKey(x => x.ID);

            builder.Property(x => x.ExpenseNumber)
                .IsRequired()
                .HasMaxLength(30);

            builder.HasIndex(x => x.ExpenseNumber)
                .IsUnique();

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.Property(x => x.VendorName)
                .HasMaxLength(200);

            builder.Property(x => x.InvoiceNumber)
                .HasMaxLength(100);

            builder.Property(x => x.TransactionReference)
                .HasMaxLength(150);

            builder.Property(x => x.Currency)
                .HasMaxLength(3)
                .IsRequired();

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.Property(x => x.TaxAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.Category)
                .HasConversion<int>();

            builder.Property(x => x.PaymentMethod)
                .HasConversion<int>();

            builder.Property(x => x.Status)
                .HasConversion<int>();

            builder.HasIndex(x => new
            {
                x.GymId,
                x.BranchId,
                x.ExpenseDateUtc
            });

            builder.HasIndex(x => new
            {
                x.GymId,
                x.BranchId,
                x.Status
            });

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
