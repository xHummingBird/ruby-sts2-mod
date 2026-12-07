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
        "attack (3).wav",
        "attack (4).wav",
        "attack (5).wav",
        "attack (6).wav",
        "attack (7).wav"
    };
    
    private static readonly string[] slashSfx =
    {
        "attack (1).wav",
        "attack (2).wav",
        "attack (3).wav",
        "attack (4).wav",
        "attack (5).wav",
        "attack (6).wav",
        "attack (7).wav",
        "slash_attack (1).wav",
        "slash_attack (2).wav",
    };
    
    private static readonly string[] attackMedSfx =
    {
        "attack_medium (1).wav",
        "attack_medium (2).wav",
        "attack_medium (3).wav",
        "attack_medium (4).wav",
        "attack_medium (5).wav",
        "attack_medium (6).wav",
        "attack_medium (7).wav"
    };
    
    private static readonly string[] attackHighSfx =
    {
        "attack_high (1).wav",
        "attack_high (2).wav",
        "attack_high (3).wav",
        "attack_high (4).wav"
    };
    
    private static readonly string[] gunAttackSfx =
    {
        "gun_attack (1).wav",
        "gun_attack (2).wav",
        "gun_attack (3).wav",
        "gun_attack (4).wav",
        "gun_attack (5).wav"
    };

    private static readonly string[] phraseSfx =
    {
        "phrase (1).wav",
        "phrase (2).wav",
        "phrase (3).wav",
        "phrase (4).wav",
        "phrase (5).wav",
        "phrase (6).wav",
        "phrase (7).wav",
        "phrase (8).wav",
        "phrase (9).wav",
        "phrase (10).wav",
        "phrase (11).wav",
        "phrase (12).wav",
    };

    private static readonly string[] gunAttackSfx =
    {
        "gun_attack (1).wav",
        "gun_attack (2).wav",
        "gun_attack (3).wav",
        "gun_attack (4).wav",
        "gun_attack (5).wav"     
    };

    private static readonly string[] damagedSfx =
    {
        "hit_low (1).wav",
        "hit_low (2).wav",
        "hit_low (3).wav",
    };

    private static readonly string[] highDamagedSfx =
    {
        "hit_high (1).wav",
        "hit_high (2).wav",
        "hit_high (3).wav",
    };

    private static readonly string[] criticalDamagedSfx =
    {
        "hit_critical (1).wav",
        "hit_critical (2).wav",
        "hit_critical (3).wav",
        "hit_critical (4).wav",
    };

    private static readonly string[] victorySfx =
    {
        "victory_1.mp3",
        "victory_2.wav",
        "victory_3.wav",
        "victory_4.wav",
        "victory_5.wav"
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
    
    public static void PlayRandomGunAttack()
    {
        PlayRandom(gunAttackSfx);
    }

    public static void PlayRandomGun()
    {
        PlayRandom(gunAttackSfx);
    }

    public static void PlayRandomPhrase()
    {
        PlayRandom(phraseSfx);   
    }

    public static void PlayRandomSlash()
    {
        PlayRandom(slashSfx);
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

        SfxCmd.Play(path, 0.7f);
    }
    
    public static void PlayCustom(string fileName, float volume = 0.7f)
    {
        string path =
            $"res://Ruby/sounds/{GetLanguageFolder()}/{fileName}";

        SfxCmd.Play(path, volume);
    }
}
