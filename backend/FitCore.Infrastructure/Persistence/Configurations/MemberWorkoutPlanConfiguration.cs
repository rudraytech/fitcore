using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class MemberWorkoutPlanConfiguration : IEntityTypeConfiguration<MemberWorkoutPlan>
    {
        public void Configure(EntityTypeBuilder<MemberWorkoutPlan> builder)
        {
            builder.ToTable("MemberWorkoutPlans");

            builder.Property(x => x.Status).HasMaxLength(30).IsRequired();

            builder.HasIndex(x => new { x.MemberId, x.Status });

            builder.Property(x => x.Notes)
                .HasMaxLength(1000);

            builder.HasOne(x => x.Member)
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.WorkoutPlan)
                .WithMany()
                .HasForeignKey(x => x.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Sessions)
                .WithOne(x => x.MemberWorkoutPlan)
                .HasForeignKey(x => x.MemberWorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
