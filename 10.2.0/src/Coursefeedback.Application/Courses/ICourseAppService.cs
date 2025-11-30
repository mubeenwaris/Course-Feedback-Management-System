using Abp.Application.Services;
using Coursefeedback.Courses.Dto;

namespace Coursefeedback.Courses;

public interface ICourseAppService : IAsyncCrudAppService<CourseDto, int, PagedCourseResultRequestDto, CreateUpdateCourseDto, CreateUpdateCourseDto>
{
}

