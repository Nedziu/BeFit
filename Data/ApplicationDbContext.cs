using BeFit.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace BeFit.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<ExerciseType> ExerciseTypes => Set<ExerciseType>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<PerformedExercise> PerformedExercises => Set<PerformedExercise>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<ExerciseType>().HasIndex(x=>x.Name).IsUnique();
        b.Entity<PerformedExercise>().Property(x=>x.Weight).HasPrecision(8, 2);
        b.Entity<PerformedExercise>().HasOne(x=>x.TrainingSession).WithMany(x=>x.Exercises).OnDelete(DeleteBehavior.Cascade);
        b.Entity<PerformedExercise>().HasOne(x=>x.ExerciseType).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
