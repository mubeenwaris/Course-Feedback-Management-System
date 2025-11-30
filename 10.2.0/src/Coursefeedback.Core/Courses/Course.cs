using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Coursefeedback.Courses;

public class Course : FullAuditedEntity<int>, IMustHaveTenant
{
    public const int MaxNameLength = 128;
    public const int MaxInstructorLength = 128;

    public int TenantId { get; set; }

    [Required]
    [StringLength(MaxNameLength)]
    public string CourseName { get; set; } = string.Empty;

    [Required]
    [StringLength(MaxInstructorLength)]
    public string InstructorName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

