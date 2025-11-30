using System.ComponentModel.DataAnnotations;

namespace Coursefeedback.Configuration.Dto;

public class FeedbackSettingDto
{
    [Range(1, 1000)]
    public int MaxFeedbackPerCourse { get; set; }
}


