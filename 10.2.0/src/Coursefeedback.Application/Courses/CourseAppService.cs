using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Coursefeedback.Authorization;
using Coursefeedback.Courses.Dto;
using Microsoft.EntityFrameworkCore;
using Abp.UI;

namespace Coursefeedback.Courses;

[AbpAuthorize(PermissionNames.Pages_Courses)]
public class CourseAppService : AsyncCrudAppService<Course, CourseDto, int, PagedCourseResultRequestDto, CreateUpdateCourseDto, CreateUpdateCourseDto>, ICourseAppService
{
    public CourseAppService(IRepository<Course, int> repository)
        : base(repository)
    {
        CreatePermissionName = PermissionNames.Pages_Courses;
        UpdatePermissionName = PermissionNames.Pages_Courses;
        DeletePermissionName = PermissionNames.Pages_Courses;
        GetAllPermissionName = PermissionNames.Pages_Courses;
    }

    protected override IQueryable<Course> CreateFilteredQuery(PagedCourseResultRequestDto input)
    {
        return Repository.GetAll()
            .WhereIf(!string.IsNullOrWhiteSpace(input.Keyword),
                x => x.CourseName.Contains(input.Keyword!) || x.InstructorName.Contains(input.Keyword!))
            .WhereIf(input.IsActive.HasValue, x => x.IsActive == input.IsActive);
    }

    public override async Task<CourseDto> CreateAsync(CreateUpdateCourseDto input)
    {
        await EnsureCourseNameIsUniqueAsync(input.CourseName, null);
        return await base.CreateAsync(input);
    }

    public override async Task<CourseDto> UpdateAsync(CreateUpdateCourseDto input)
    {
        await EnsureCourseNameIsUniqueAsync(input.CourseName, input.Id);
        return await base.UpdateAsync(input);
    }

    private async Task EnsureCourseNameIsUniqueAsync(string courseName, int? currentId)
    {
        var existingQuery = Repository.GetAll()
            .Where(x => x.CourseName == courseName);

        if (currentId.HasValue)
        {
            existingQuery = existingQuery.Where(x => x.Id != currentId.Value);
        }

        var exists = await existingQuery.AnyAsync();
        if (exists)
        {
            throw new UserFriendlyException(L("CourseNameAlreadyExists", courseName));
        }
    }
}

