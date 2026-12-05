using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branches");

            builder.HasKey(x => x.ID);

            builder.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.Code)
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(x => x.Address)
                .HasMaxLength(300);

            builder.HasOne(x => x.Gym)
                .WithMany(x => x.Branches)
                .HasForeignKey(x => x.GymId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PostalCode)
                .WithMany()
                .HasForeignKey(x => x.PostalCodeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.GymId, x.Code })
                .IsUnique();
        }
    }
}
