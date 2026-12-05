using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class WorkoutPlanExerciseConfiguration : IEntityTypeConfiguration<WorkoutPlanExercise>
    {
        public void Configure(EntityTypeBuilder<WorkoutPlanExercise> builder)
        {
            builder.ToTable("WorkoutPlanExercises");

            builder.Property(x => x.TargetWeightKg).HasPrecision(8, 2);

            builder.HasOne(x => x.WorkoutPlanDay)
                .WithMany(x => x.Exercises)
                .HasForeignKey(x => x.WorkoutPlanDayId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Exercise)
                .WithMany(x => x.PlanExercises)
                .HasForeignKey(x => x.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
