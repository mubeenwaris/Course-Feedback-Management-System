#nullable enable
using System;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Coursefeedback.Feedbacks;

namespace Coursefeedback.Feedbacks.Dto;

[AutoMapFrom(typeof(Feedback))]
public class FeedbackDto : EntityDto<int>
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public string StudentName { get; set; } = string.Empty;

    public string Comment { get; set; } = string.Empty;

    public int Rating { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ProofFileName { get; set; }

    public string? ProofFilePath { get; set; }
}


