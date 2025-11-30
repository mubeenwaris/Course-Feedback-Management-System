using Coursefeedback.Debugging;

namespace Coursefeedback;

public class CoursefeedbackConsts
{
    public const string LocalizationSourceName = "Coursefeedback";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "fcfec3a2ba33470fb65e60eea79b3492";
}
