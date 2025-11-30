using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Coursefeedback.Feedbacks.Dto;

namespace Coursefeedback.Feedbacks;

public interface IFeedbackAppService : IAsyncCrudAppService<FeedbackDto, int, PagedFeedbackResultRequestDto, CreateUpdateFeedbackDto, CreateUpdateFeedbackDto>
{
    Task<List<CourseRatingSummaryDto>> GetTopCoursesAsync(int top = 5);

    Task<int> GetTotalFeedbackCountAsync();
}


