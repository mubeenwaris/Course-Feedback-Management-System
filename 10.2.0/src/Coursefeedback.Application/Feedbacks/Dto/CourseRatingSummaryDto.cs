namespace Coursefeedback.Feedbacks.Dto;

public class CourseRatingSummaryDto
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public double AverageRating { get; set; }

    public int FeedbackCount { get; set; }
}


