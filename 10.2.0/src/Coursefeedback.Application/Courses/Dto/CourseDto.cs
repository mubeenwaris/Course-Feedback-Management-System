using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Coursefeedback.Courses;

namespace Coursefeedback.Courses.Dto;

[AutoMapFrom(typeof(Course))]
public class CourseDto : EntityDto<int>
{
    public string CourseName { get; set; } = string.Empty;

    public string InstructorName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}


