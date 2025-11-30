using Abp.Authorization;
using Abp.Runtime.Session;
using Coursefeedback.Configuration.Dto;
using System.Threading.Tasks;

namespace Coursefeedback.Configuration;

[AbpAuthorize]
public class ConfigurationAppService : CoursefeedbackAppServiceBase, IConfigurationAppService
{
    public async Task ChangeUiTheme(ChangeUiThemeInput input)
    {
        await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
    }

    public async Task<FeedbackSettingDto> GetFeedbackSettingAsync()
    {
        var value = await GetMaxFeedbackSettingValueAsync();
        return new FeedbackSettingDto { MaxFeedbackPerCourse = value };
    }

    public async Task UpdateFeedbackSettingAsync(FeedbackSettingDto input)
    {
        if (AbpSession.TenantId.HasValue)
        {
            await SettingManager.ChangeSettingForTenantAsync(AbpSession.TenantId.Value, AppSettingNames.MaxFeedbackPerCourse, input.MaxFeedbackPerCourse.ToString());
        }
        else
        {
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.MaxFeedbackPerCourse, input.MaxFeedbackPerCourse.ToString());
        }
    }

    private async Task<int> GetMaxFeedbackSettingValueAsync()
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

        return int.TryParse(rawValue, out var parsed) ? parsed : 100;
    }
}
