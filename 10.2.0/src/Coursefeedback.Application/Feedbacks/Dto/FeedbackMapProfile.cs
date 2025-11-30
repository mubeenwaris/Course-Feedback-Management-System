using AutoMapper;
using Coursefeedback.Feedbacks;

namespace Coursefeedback.Feedbacks.Dto;

public class FeedbackMapProfile : Profile
{
    public FeedbackMapProfile()
    {
        CreateMap<Feedback, FeedbackDto>()
            .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course != null ? src.Course.CourseName : string.Empty));
    }
}

