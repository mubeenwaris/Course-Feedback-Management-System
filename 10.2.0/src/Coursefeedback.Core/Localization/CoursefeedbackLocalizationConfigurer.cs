using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace Coursefeedback.Localization;

public static class CoursefeedbackLocalizationConfigurer
{
    public static void Configure(ILocalizationConfiguration localizationConfiguration)
    {
        localizationConfiguration.Sources.Add(
            new DictionaryBasedLocalizationSource(CoursefeedbackConsts.LocalizationSourceName,
                new XmlEmbeddedFileLocalizationDictionaryProvider(
                    typeof(CoursefeedbackLocalizationConfigurer).GetAssembly(),
                    "Coursefeedback.Localization.SourceFiles"
                )
            )
        );
    }
}
