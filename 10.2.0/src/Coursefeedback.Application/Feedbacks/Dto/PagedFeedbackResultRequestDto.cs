#nullable enable
using System;
using Abp.Application.Services.Dto;

namespace Coursefeedback.Feedbacks.Dto;

public class PagedFeedbackResultRequestDto : PagedAndSortedResultRequestDto
{
    public int? CourseId { get; set; }

    public string? Keyword { get; set; }

    public int? MinRating { get; set; }

    public int? MaxRating { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}


