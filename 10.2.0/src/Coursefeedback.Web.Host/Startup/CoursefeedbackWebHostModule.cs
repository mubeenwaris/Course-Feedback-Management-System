using Abp.Hangfire;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Coursefeedback.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Coursefeedback.Web.Host.Startup
{
    [DependsOn(
       typeof(CoursefeedbackWebCoreModule),
       typeof(AbpHangfireAspNetCoreModule))]
    public class CoursefeedbackWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public CoursefeedbackWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(CoursefeedbackWebHostModule).GetAssembly());
        }
    }
}
