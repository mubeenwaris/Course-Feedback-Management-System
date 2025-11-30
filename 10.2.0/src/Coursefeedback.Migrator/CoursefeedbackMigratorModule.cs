using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Coursefeedback.Configuration;
using Coursefeedback.EntityFrameworkCore;
using Coursefeedback.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace Coursefeedback.Migrator;

[DependsOn(typeof(CoursefeedbackEntityFrameworkModule))]
public class CoursefeedbackMigratorModule : AbpModule
{
    private readonly IConfigurationRoot _appConfiguration;

    public CoursefeedbackMigratorModule(CoursefeedbackEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

        _appConfiguration = AppConfigurations.Get(
            typeof(CoursefeedbackMigratorModule).GetAssembly().GetDirectoryPathOrNull()
        );
    }

    public override void PreInitialize()
    {
        Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
            CoursefeedbackConsts.ConnectionStringName
        );

        Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        Configuration.ReplaceService(
            typeof(IEventBus),
            () => IocManager.IocContainer.Register(
                Component.For<IEventBus>().Instance(NullEventBus.Instance)
            )
        );
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(CoursefeedbackMigratorModule).GetAssembly());
        ServiceCollectionRegistrar.Register(IocManager);
    }
}
