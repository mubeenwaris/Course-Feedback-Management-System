using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.MultiTenancy;
using Coursefeedback.Courses;
using Coursefeedback.MultiTenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coursefeedback.Feedbacks.Jobs;

public class CourseFeedbackReminderJob : ITransientDependency
{
    private readonly IRepository<Course, int> _courseRepository;
    private readonly IRepository<Feedback, int> _feedbackRepository;
    private readonly IRepository<Tenant, int> _tenantRepository;
    private readonly IUnitOfWorkManager _unitOfWorkManager;
    private readonly ILogger<CourseFeedbackReminderJob> _logger;

    public CourseFeedbackReminderJob(
        IRepository<Course, int> courseRepository,
        IRepository<Feedback, int> feedbackRepository,
        IRepository<Tenant, int> tenantRepository,
        IUnitOfWorkManager unitOfWorkManager,
        ILogger<CourseFeedbackReminderJob> logger)
    {
        _courseRepository = courseRepository;
        _feedbackRepository = feedbackRepository;
        _tenantRepository = tenantRepository;
        _unitOfWorkManager = unitOfWorkManager;
        _logger = logger;
    }

    public async Task CheckCoursesAsync()
    {
        var tenants = await _tenantRepository.GetAllListAsync();

        foreach (var tenant in tenants)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                using (_unitOfWorkManager.Current.SetTenantId(tenant.Id))
                {
                    await CheckTenantCoursesAsync();
                }

                await uow.CompleteAsync();
            }
        }
    }

    private async Task CheckTenantCoursesAsync()
    {
        var threshold = DateTime.UtcNow.AddDays(-10);
        var courses = await _courseRepository.GetAll()
            .Where(c => c.IsActive)
            .ToListAsync();

        foreach (var course in courses)
        {
            var hasRecentFeedback = await _feedbackRepository.GetAll()
                .AnyAsync(f => f.CourseId == course.Id && f.CreatedDate >= threshold);

            if (!hasRecentFeedback)
            {
                _logger.LogInformation("No feedback received for Course {CourseName} in last 10 days.", course.CourseName);
            }
        }
    }
}


