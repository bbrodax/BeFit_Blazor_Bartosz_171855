using Befit.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Befit.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<ExerciseType> ExerciseTypes => Set<ExerciseType>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<CompletedExercise> CompletedExercises => Set<CompletedExercise>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<CompletedExercise>()
            .HasOne(x => x.TrainingSession).WithMany(x => x.CompletedExercises)
            .HasForeignKey(x => x.TrainingSessionId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CompletedExercise>()
            .HasOne(x => x.ExerciseType).WithMany(x => x.CompletedExercises)
            .HasForeignKey(x => x.ExerciseTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ExerciseType>().HasIndex(x => x.Name).IsUnique();
    }
}
