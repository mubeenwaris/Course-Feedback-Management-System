using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Coursefeedback.EntityFrameworkCore;
using Coursefeedback.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace Coursefeedback.Web.Tests;

[DependsOn(
    typeof(CoursefeedbackWebMvcModule),
    typeof(AbpAspNetCoreTestBaseModule)
)]
public class CoursefeedbackWebTestModule : AbpModule
{
    public CoursefeedbackWebTestModule(CoursefeedbackEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
    }

    public override void PreInitialize()
    {
        Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(CoursefeedbackWebTestModule).GetAssembly());
    }

    public override void PostInitialize()
    {
        IocManager.Resolve<ApplicationPartManager>()
            .AddApplicationPartsIfNotAddedBefore(typeof(CoursefeedbackWebMvcModule).Assembly);
    }
}