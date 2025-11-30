#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.UI;
using Coursefeedback.Authorization;
using Coursefeedback.Configuration;
using Coursefeedback.Feedbacks.Dto;
using Microsoft.EntityFrameworkCore;
using Abp.Timing;

namespace Coursefeedback.Feedbacks;

[AbpAuthorize(PermissionNames.Pages_Feedbacks)]
public class FeedbackAppService : AsyncCrudAppService<Feedback, FeedbackDto, int, PagedFeedbackResultRequestDto, CreateUpdateFeedbackDto, CreateUpdateFeedbackDto>, IFeedbackAppService
{
    private static readonly string[] AllowedExtensions = new[] { ".pdf", ".png", ".jpg", ".jpeg" };
    private readonly IRepository<Coursefeedback.Courses.Course, int> _courseRepository;

    public FeedbackAppService(
        IRepository<Feedback, int> repository,
        IRepository<Coursefeedback.Courses.Course, int> courseRepository)
        : base(repository)
    {
        _courseRepository = courseRepository;

        CreatePermissionName = PermissionNames.Pages_Feedbacks;
        UpdatePermissionName = PermissionNames.Pages_Feedbacks;
        DeletePermissionName = PermissionNames.Pages_Feedbacks;
        GetAllPermissionName = PermissionNames.Pages_Feedbacks;
        GetPermissionName = PermissionNames.Pages_Feedbacks;
    }

    protected override IQueryable<Feedback> CreateFilteredQuery(PagedFeedbackResultRequestDto input)
    {
        var query = Repository.GetAllIncluding(f => f.Course)
            .WhereIf(input.CourseId.HasValue, f => f.CourseId == input.CourseId)
            .WhereIf(!string.IsNullOrWhiteSpace(input.Keyword),
                f => f.StudentName.Contains(input.Keyword!) || f.Comment.Contains(input.Keyword!))
            .WhereIf(input.MinRating.HasValue, f => f.Rating >= input.MinRating)
            .WhereIf(input.MaxRating.HasValue, f => f.Rating <= input.MaxRating)
            .WhereIf(input.FromDate.HasValue, f => f.CreatedDate >= input.FromDate.Value)
            .WhereIf(input.ToDate.HasValue, f => f.CreatedDate <= input.ToDate.Value);

        return query;
    }

    public override async Task<FeedbackDto> CreateAsync(CreateUpdateFeedbackDto input)
    {
        await ValidateFeedbackInputAsync(input, isUpdate: false);
        return await base.CreateAsync(input);
    }

    public override async Task<FeedbackDto> UpdateAsync(CreateUpdateFeedbackDto input)
    {
        await ValidateFeedbackInputAsync(input, isUpdate: true);
        return await base.UpdateAsync(input);
    }

    public async Task<List<CourseRatingSummaryDto>> GetTopCoursesAsync(int top = 5)
    {
        var query = Repository.GetAllIncluding(f => f.Course)
            .GroupBy(f => new { f.CourseId, f.Course!.CourseName })
            .Select(g => new CourseRatingSummaryDto
            {
                CourseId = g.Key.CourseId,
                CourseName = g.Key.CourseName,
                AverageRating = g.Average(x => x.Rating),
                FeedbackCount = g.Count()
            })
            .OrderByDescending(x => x.AverageRating)
            .ThenByDescending(x => x.FeedbackCount)
            .Take(top);

        return await query.ToListAsync();
    }

    public async Task<int> GetTotalFeedbackCountAsync()
    {
        return await Repository.CountAsync();
    }

    protected override Feedback MapToEntity(CreateUpdateFeedbackDto dto)
    {
        var entity = base.MapToEntity(dto);
        if (entity.CreatedDate == default)
        {
            entity.CreatedDate = Clock.Now;
        }

        return entity;
    }

    protected override FeedbackDto MapToEntityDto(Feedback entity)
    {
        var dto = base.MapToEntityDto(entity);
        dto.CourseName = entity.Course?.CourseName ?? dto.CourseName;
        return dto;
    }

    private async Task ValidateFeedbackInputAsync(CreateUpdateFeedbackDto input, bool isUpdate)
    {
        await EnsureCourseExistsAsync(input.CourseId);
        await EnsureProofFileIsValidAsync(input.ProofFileName);
        await EnsureFeedbackLimitNotExceededAsync(input.CourseId, isUpdate ? input.Id : (int?)null);

        if (input.Rating is < 1 or > 5)
        {
            throw new UserFriendlyException(L("RatingMustBeBetween", 1, 5));
        }
    }

    private async Task EnsureCourseExistsAsync(int courseId)
    {
        var courseExists = await _courseRepository.GetAll().AnyAsync(c => c.Id == courseId);
        if (!courseExists)
        {
            throw new UserFriendlyException(L("CourseNotFound"));
        }
    }

    private Task EnsureProofFileIsValidAsync(string? fileName)
    {
        if (string.IsNullOrEmpty(fileName))
        {
            return Task.CompletedTask;
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new UserFriendlyException(L("InvalidProofFileType"));
        }

        return Task.CompletedTask;
    }

    private async Task EnsureFeedbackLimitNotExceededAsync(int courseId, int? currentFeedbackId)
    {
        var maxValue = await GetMaxFeedbackSettingAsync();

        var query = Repository.GetAll().Where(f => f.CourseId == courseId);
        if (currentFeedbackId.HasValue)
        {
            query = query.Where(f => f.Id != currentFeedbackId.Value);
        }

        var count = await query.CountAsync();
        if (count >= maxValue)
        {
            throw new UserFriendlyException(L("MaxFeedbackLimitReached"));
        }
    }

    private async Task<int> GetMaxFeedbackSettingAsync()
    {
        string rawValue;
        if (AbpSession.TenantId.HasValue)
        {
            rawValue = await SettingManager.GetSettingValueForTenantAsync(AppSettingNames.MaxFeedbackPerCourse, AbpSession.TenantId.Value);
        }
        else
        {
            rawValue = await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.MaxFeedbackPerCourse);
        }

        return int.TryParse(rawValue, out var value) ? value : 100;
    }
}

