using CodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirst.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseClass> CourseClasses => Set<CourseClass>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>()
            .HasIndex(x => x.StudentCode)
            .IsUnique();

        modelBuilder.Entity<Student>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Teacher>()
            .HasIndex(x => x.TeacherCode)
            .IsUnique();

        modelBuilder.Entity<Teacher>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Course>()
            .HasIndex(x => x.CourseCode)
            .IsUnique();

        modelBuilder.Entity<CourseClass>()
            .HasIndex(x => x.ClassCode)
            .IsUnique();

        modelBuilder.Entity<Enrollment>()
            .HasIndex(x => new { x.StudentId, x.CourseClassId })
            .IsUnique();

        modelBuilder.Entity<CourseClass>()
            .HasOne(x => x.Course)
            .WithMany(x => x.CourseClasses)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CourseClass>()
            .HasOne(x => x.Teacher)
            .WithMany(x => x.CourseClasses)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasOne(x => x.Student)
            .WithMany(x => x.Enrollments)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasOne(x => x.CourseClass)
            .WithMany(x => x.Enrollments)
            .HasForeignKey(x => x.CourseClassId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
