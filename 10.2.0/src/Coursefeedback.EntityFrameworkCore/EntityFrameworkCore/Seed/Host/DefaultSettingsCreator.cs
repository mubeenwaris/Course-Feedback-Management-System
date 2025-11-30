using Abp.Configuration;
using Abp.Localization;
using Abp.MultiTenancy;
using Abp.Net.Mail;
using Coursefeedback.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Coursefeedback.EntityFrameworkCore.Seed.Host;

public class DefaultSettingsCreator
{
    private readonly CoursefeedbackDbContext _context;

    public DefaultSettingsCreator(CoursefeedbackDbContext context)
    {
        _context = context;
    }

    public void Create()
    {
        int? tenantId = null;

        if (CoursefeedbackConsts.MultiTenancyEnabled == false)
        {
            tenantId = MultiTenancyConsts.DefaultTenantId;
        }

        // Emailing
        AddSettingIfNotExists(EmailSettingNames.DefaultFromAddress, "admin@mydomain.com", tenantId);
        AddSettingIfNotExists(EmailSettingNames.DefaultFromDisplayName, "mydomain.com mailer", tenantId);

        // Languages
        AddSettingIfNotExists(LocalizationSettingNames.DefaultLanguage, "en", tenantId);

        AddSettingIfNotExists(AppSettingNames.MaxFeedbackPerCourse, "100", tenantId);
    }

    private void AddSettingIfNotExists(string name, string value, int? tenantId = null)
    {
        if (_context.Settings.IgnoreQueryFilters().Any(s => s.Name == name && s.TenantId == tenantId && s.UserId == null))
        {
            return;
        }

        _context.Settings.Add(new Setting(tenantId, null, name, value));
        _context.SaveChanges();
    }
}
