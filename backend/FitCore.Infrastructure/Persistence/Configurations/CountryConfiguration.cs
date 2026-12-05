using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.ToTable("Countries");
            builder.HasKey(x => x.ID);
            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x =>  x.Iso2Code)
                .HasMaxLength(2)
                .IsRequired();

            builder.Property(x => x.Iso3Code)
                .HasMaxLength(3)
                .IsRequired();

            builder.Property(x => x.PhoneCode)
                .HasMaxLength(10);

            builder.HasIndex(x => x.Iso2Code)
                .IsUnique();
        }
    }
}
