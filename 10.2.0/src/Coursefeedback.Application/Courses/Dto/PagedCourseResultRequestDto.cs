#nullable enable
using Abp.Application.Services.Dto;

namespace Coursefeedback.Courses.Dto;

public class PagedCourseResultRequestDto : PagedAndSortedResultRequestDto
{
    public string? Keyword { get; set; }

    public bool? IsActive { get; set; }
}


