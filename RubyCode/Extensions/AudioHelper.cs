using MegaCrit.Sts2.Core.Commands;

namespace Ruby.RubyCode.Extensions;

public static class AudioHelper
{
    private static readonly Random rng = new();

    // =========================================================================
    // AUDIO FILES
    // =========================================================================

    private static readonly string[] attackSfx =
    {
        "attack (1).wav",
        "attack (2).wav",
        "attack (3).wav"
    };

    private static readonly string[] damagedSfx =
    {
        "hit.wav",
        "hit_high.wav"
    };

    private static readonly string[] highDamagedSfx =
    {
        "hit_high.wav"
    };

    private static readonly string[] criticalDamagedSfx =
    {
        "hit_critical.wav"
    };

    private static readonly string[] victorySfx =
    {
        "victory (1).wav",
        "victory (2).wav"
    };

    private static readonly string[] gameoverSfx =
    {
        "gameover (1).wav",
        "gameover (2).wav",
        "gameover (3).wav"
    };

    // =========================================================================
    // PLAY METHODS
    // =========================================================================

    public static void PlayRandomAttack()
    {
        PlayRandom(attackSfx);
    }

    public static void PlayRandomDamaged()
    {
        PlayRandom(damagedSfx);
    }

    public static void PlayRandomDamagedHigh()
    {
        PlayRandom(highDamagedSfx);
    }

    public static void PlayRandomDamagedCritical()
    {
        PlayRandom(criticalDamagedSfx);
    }

    public static void PlayRandomVictory()
    {
        PlayRandom(victorySfx);
    }

    public static void PlayRandomGameover()
    {
        PlayRandom(gameoverSfx);
    }

    // =========================================================================
    // LANGUAGE
    // =========================================================================

    private static string GetLanguageFolder()
    {
        return RubyConfig.Voice switch
        {
            VoiceLanguage.Japanese => "jp",
            _ => "eng"
        };
    }

    // =========================================================================
    // PLAY
    // =========================================================================

    private static void PlayRandom(string[] pool)
    {
        if (pool.Length == 0)
            return;

        string fileName =
            pool[rng.Next(pool.Length)];

        string path =
            $"res://Ruby/sounds/{GetLanguageFolder()}/{fileName}";

        SfxCmd.Play(path, 0.9f);
    }
}