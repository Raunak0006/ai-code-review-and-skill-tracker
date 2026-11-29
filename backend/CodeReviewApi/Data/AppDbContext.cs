using Microsoft.EntityFrameworkCore;
using CodeReviewApi.Models;

namespace CodeReviewApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Submission> Submissions { get; set; } = null!;
        public DbSet<TestResult> TestResults { get; set; } = null!;
        public DbSet<Feedback> Feedbacks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique index on Student.Email
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            // Student 1-to-many Submission
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Submissions)
                .WithOne(sub => sub.Student)
                .HasForeignKey(sub => sub.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Submission 1-to-many TestResult
            modelBuilder.Entity<Submission>()
                .HasMany(sub => sub.TestResults)
                .WithOne(tr => tr.Submission)
                .HasForeignKey(tr => tr.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Submission 1-to-many Feedback
            modelBuilder.Entity<Submission>()
                .HasMany(sub => sub.Feedbacks)
                .WithOne(f => f.Submission)
                .HasForeignKey(f => f.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
