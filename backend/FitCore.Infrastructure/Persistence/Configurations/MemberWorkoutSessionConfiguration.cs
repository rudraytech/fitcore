using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class MemberWorkoutSessionConfiguration : IEntityTypeConfiguration<MemberWorkoutSession>
    {
        public void Configure(EntityTypeBuilder<MemberWorkoutSession> builder)
        {
            builder.ToTable("MemberWorkoutSessions");

            builder.Property(x => x.Status)
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(x => x.Notes)
                .HasMaxLength(1000);

            // Member Workout Plan relationship
            builder.HasOne(x => x.MemberWorkoutPlan)
                .WithMany(x => x.Sessions)
                .HasForeignKey(x => x.MemberWorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            // Exercise Logs relationship
            builder.HasMany(x => x.ExerciseLogs)
                .WithOne(x => x.MemberWorkoutSession)
                .HasForeignKey(x => x.MemberWorkoutSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Session index
            builder.HasIndex(x => new
            {
                x.MemberWorkoutPlanId,
                x.ScheduledDate,
                x.DayNumber
            });
        }
    }
}
