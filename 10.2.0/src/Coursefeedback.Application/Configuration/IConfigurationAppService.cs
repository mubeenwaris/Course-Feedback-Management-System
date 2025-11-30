using Coursefeedback.Configuration.Dto;
using System.Threading.Tasks;

namespace Coursefeedback.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
    Task<FeedbackSettingDto> GetFeedbackSettingAsync();
    Task UpdateFeedbackSettingAsync(FeedbackSettingDto input);
}
