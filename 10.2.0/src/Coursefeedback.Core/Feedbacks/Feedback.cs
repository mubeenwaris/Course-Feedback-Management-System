#nullable enable
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Coursefeedback.Courses;
using System;
using System.ComponentModel.DataAnnotations;

namespace Coursefeedback.Feedbacks;

public class Feedback : FullAuditedEntity<int>, IMustHaveTenant
{
    public const int MaxStudentNameLength = 128;
    public const int MaxCommentLength = 1024;

    public int TenantId { get; set; }

    public int CourseId { get; set; }

    [Required]
    [StringLength(MaxStudentNameLength)]
    public string StudentName { get; set; } = string.Empty;

    [Required]
    [StringLength(MaxCommentLength)]
    public string Comment { get; set; } = string.Empty;

    public int Rating { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public string? ProofFileName { get; set; }

    public string? ProofFilePath { get; set; }

    public Course? Course { get; set; }
}

