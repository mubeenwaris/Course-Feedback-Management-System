using Abp.AutoMapper;
using Coursefeedback.Courses;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;

namespace Coursefeedback.Courses.Dto;

[AutoMapTo(typeof(Course))]
public class CreateUpdateCourseDto : EntityDto<int>
{
    [Required]
    [StringLength(Course.MaxNameLength)]
    public string CourseName { get; set; } = string.Empty;

    [Required]
    [StringLength(Course.MaxInstructorLength)]
    public string InstructorName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

