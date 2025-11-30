using Abp.Zero.EntityFrameworkCore;
using Coursefeedback.Authorization.Roles;
using Coursefeedback.Authorization.Users;
using Coursefeedback.Courses;
using Coursefeedback.Feedbacks;
using Coursefeedback.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace Coursefeedback.EntityFrameworkCore;

public class CoursefeedbackDbContext : AbpZeroDbContext<Tenant, Role, User, CoursefeedbackDbContext>
{
    public virtual DbSet<Course> Courses { get; set; }
    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public CoursefeedbackDbContext(DbContextOptions<CoursefeedbackDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Course>(b =>
        {
            b.ToTable("Courses");
            b.Property(x => x.CourseName).IsRequired().HasMaxLength(Course.MaxNameLength);
            b.Property(x => x.InstructorName).IsRequired().HasMaxLength(Course.MaxInstructorLength);
            b.HasIndex(x => new { x.TenantId, x.CourseName }).IsUnique();
        });

        modelBuilder.Entity<Feedback>(b =>
        {
            b.ToTable("Feedbacks");
            b.Property(x => x.StudentName).IsRequired().HasMaxLength(Feedback.MaxStudentNameLength);
            b.Property(x => x.Comment).IsRequired().HasMaxLength(Feedback.MaxCommentLength);
            b.Property(x => x.Rating).IsRequired();
            b.Property(x => x.CreatedDate).IsRequired();
            b.Property(x => x.ProofFileName).HasMaxLength(256);
            b.Property(x => x.ProofFilePath).HasMaxLength(1024);

            b.HasOne(x => x.Course)
                .WithMany()
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
