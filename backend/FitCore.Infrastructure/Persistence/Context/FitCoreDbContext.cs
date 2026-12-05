
using FitCore.Application.Common.Interfaces;
using FitCore.Domain.Common;
using FitCore.Domain.Entities;
using FitCore.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Infrastructure.Persistence.Context
{
    public class FitCoreDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IApplicationDbContext
    {
        private readonly ICurrentUserService _currentUserService;
        public FitCoreDbContext(DbContextOptions<FitCoreDbContext> options, ICurrentUserService currentUserService) : base(options)
        {
            _currentUserService = currentUserService;
        }

        public DbSet<Country> Countries => Set<Country>();
        public DbSet<State> States => Set<State>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<PostalCode> PostalCodes => Set<PostalCode>();
        public DbSet<Gym> Gyms => Set<Gym>();
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Member> Members => Set<Member>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<MemberAttendance> MemberAttendances => Set<MemberAttendance>();
        public DbSet<EmployeeAttendance> EmployeeAttendances => Set<EmployeeAttendance>();
        public DbSet<MembershipPlan> MembershipPlans => Set<MembershipPlan>();
        public DbSet<WorkoutPlan> WorkoutPlans => Set<WorkoutPlan>();
        public DbSet<Exercise> Exercises => Set<Exercise>();
        public DbSet<WorkoutPlanDay> WorkoutPlanDays => Set<WorkoutPlanDay>();
        public DbSet<WorkoutPlanExercise> WorkoutPlanExercises => Set<WorkoutPlanExercise>();
        public DbSet<MemberWorkoutPlan> MemberWorkoutPlans => Set<MemberWorkoutPlan>();
        public DbSet<MemberWorkoutSession> MemberWorkoutSessions => Set<MemberWorkoutSession>();
        public DbSet<MemberExerciseLog> MemberExerciseLogs => Set<MemberExerciseLog>();
        public DbSet<MemberExerciseSetLog> MemberExerciseSetLogs => Set<MemberExerciseSetLog>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Expense> Expenses => Set<Expense>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(FitCoreDbContext).Assembly);

            // Gym -> Branch
            modelBuilder.Entity<Branch>()
                .HasOne(x => x.Gym)
                .WithMany(x => x.Branches)
                .HasForeignKey(x => x.GymId)
                .OnDelete(DeleteBehavior.NoAction);

            // Gym -> Member
            modelBuilder.Entity<Member>()
                .HasOne(x => x.Gym)
                .WithMany()
                .HasForeignKey(x => x.GymId)
                .OnDelete(DeleteBehavior.NoAction);

            // Branch -> Member
            modelBuilder.Entity<Member>()
                .HasOne(x => x.Branch)
                .WithMany(x => x.Members)
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.NoAction);

            // PostalCode -> Branch
            modelBuilder.Entity<Branch>()
                .HasOne(x => x.PostalCode)
                .WithMany()
                .HasForeignKey(x => x.PostalCodeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Refresh Tokens
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.TokenHash)
                    .HasMaxLength(128)
                    .IsRequired();

                entity.HasIndex(x => x.TokenHash)
                    .IsUnique();

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Identity tables
            modelBuilder.Entity<ApplicationUser>()
                .ToTable("FitCoreUsers");

            modelBuilder.Entity<IdentityRole<Guid>>()
                .ToTable("FitCoreRoles");

            modelBuilder.Entity<IdentityUserRole<Guid>>()
                .ToTable("FitCoreUserRoles");

            modelBuilder.Entity<IdentityUserClaim<Guid>>()
                .ToTable("FitCoreUserClaims");

            modelBuilder.Entity<IdentityRoleClaim<Guid>>()
                .ToTable("FitCoreRoleClaims");

            modelBuilder.Entity<IdentityUserLogin<Guid>>()
                .ToTable("FitCoreUserLogins");

            modelBuilder.Entity<IdentityUserToken<Guid>>()
                .ToTable("FitCoreUserTokens");
        }

        public override Task<int> SaveChangesAsync(
    CancellationToken cancellationToken = default)
        {
            var currentUserId = _currentUserService.UserId;
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAtUtc = now;
                    entry.Entity.UpdatedAtUtc = now;

                    entry.Entity.CreatedBy = currentUserId;
                    entry.Entity.UpdatedBy = currentUserId;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAtUtc = now;
                    entry.Entity.UpdatedBy = currentUserId;

                    // Preserve original creation information
                    entry.Property(x => x.CreatedAtUtc).IsModified = false;
                    entry.Property(x => x.CreatedBy).IsModified = false;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
