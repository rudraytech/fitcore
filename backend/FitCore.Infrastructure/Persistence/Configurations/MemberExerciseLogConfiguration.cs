using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class MemberExerciseLogConfiguration : IEntityTypeConfiguration<MemberExerciseLog>
    {
        public void Configure(EntityTypeBuilder<MemberExerciseLog> builder)
        {
            builder.ToTable("MemberExerciseLogs");

            builder.Property(x => x.ExerciseName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Status).HasMaxLength(30).IsRequired();

            builder.HasOne(x => x.MemberWorkoutSession)
                .WithMany(x => x.ExerciseLogs)
                .HasForeignKey(x => x.MemberWorkoutSessionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
