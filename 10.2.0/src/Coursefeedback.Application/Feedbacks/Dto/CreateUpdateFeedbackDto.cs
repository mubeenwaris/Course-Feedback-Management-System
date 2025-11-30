#nullable enable
using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Coursefeedback.Feedbacks;

namespace Coursefeedback.Feedbacks.Dto;

[AutoMapTo(typeof(Feedback))]
public class CreateUpdateFeedbackDto : EntityDto<int>
{
    [Required]
    public int CourseId { get; set; }

    [Required]
    [StringLength(Feedback.MaxStudentNameLength)]
    public string StudentName { get; set; } = string.Empty;

    [Required]
    [StringLength(Feedback.MaxCommentLength)]
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }

    public string? ProofFileName { get; set; }

    public string? ProofFilePath { get; set; }
}


