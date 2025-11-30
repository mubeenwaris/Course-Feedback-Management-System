using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Coursefeedback.Authorization;

namespace Coursefeedback;

[DependsOn(
    typeof(CoursefeedbackCoreModule),
    typeof(AbpAutoMapperModule))]
public class CoursefeedbackApplicationModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Authorization.Providers.Add<CoursefeedbackAuthorizationProvider>();
    }

    public override void Initialize()
    {
        var thisAssembly = typeof(CoursefeedbackApplicationModule).GetAssembly();

        IocManager.RegisterAssemblyByConvention(thisAssembly);

        Configuration.Modules.AbpAutoMapper().Configurators.Add(
            // Scan the assembly for classes which inherit from AutoMapper.Profile
            cfg => cfg.AddMaps(thisAssembly)
        );
    }
}
