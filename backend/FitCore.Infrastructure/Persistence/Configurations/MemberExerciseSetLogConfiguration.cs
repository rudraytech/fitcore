using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitCore.Infrastructure.Persistence.Configurations
{
    public class MemberExerciseSetLogConfiguration : IEntityTypeConfiguration<MemberExerciseSetLog>
    {
        public void Configure(EntityTypeBuilder<MemberExerciseSetLog> builder)
        {
            builder.ToTable("MemberExerciseSetLogs");

            builder.Property(x => x.WeightKg).HasPrecision(8, 2);

            builder.HasIndex(x => new
            {
                x.MemberExerciseLogId,
                x.SetNumber
            }).IsUnique();

            builder.HasOne(x => x.ExerciseLog)
                .WithMany(x => x.Sets)
                .HasForeignKey(x => x.MemberExerciseLogId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
