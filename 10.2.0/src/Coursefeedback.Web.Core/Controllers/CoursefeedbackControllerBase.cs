using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace Coursefeedback.Controllers
{
    public abstract class CoursefeedbackControllerBase : AbpController
    {
        protected CoursefeedbackControllerBase()
        {
            LocalizationSourceName = CoursefeedbackConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
