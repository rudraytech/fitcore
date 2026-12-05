using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class WorkoutPlanDayConfiguration : IEntityTypeConfiguration<WorkoutPlanDay>
    {
        public void Configure(EntityTypeBuilder<WorkoutPlanDay> builder)
        {
            builder.ToTable("WorkoutPlanDays");

            builder.Property(x => x.DayName).HasMaxLength(80).IsRequired();

            builder.HasIndex(x => new { x.WorkoutPlanId, x.DayNumber })
                .IsUnique();

            builder.HasOne(x => x.WorkoutPlan)
                .WithMany(x => x.Days)
                .HasForeignKey(x => x.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
