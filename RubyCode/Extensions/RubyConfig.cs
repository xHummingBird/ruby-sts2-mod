using BaseLib.Config;

namespace Ruby.RubyCode.Extensions;

public enum VoiceLanguage
{
    English,
    Japanese
}

public enum OstLanguage
{
    English,
    Japanese
}

public sealed class RubyConfig : SimpleModConfig
{
    [ConfigSection("Audio")]
    public static bool EnableCustomBattleMusic { get; set; } = true;

    public static bool EnableCustomVictoryMusic { get; set; } = true;

    public static bool EnableCustomGameOverMusic { get; set; } = true;
    
    [ConfigSection("OST")]
    public static OstLanguage Ost { get; set; } = OstLanguage.English;

    [ConfigSection("Voice")]
    public static VoiceLanguage Voice { get; set; } = VoiceLanguage.English;
}
