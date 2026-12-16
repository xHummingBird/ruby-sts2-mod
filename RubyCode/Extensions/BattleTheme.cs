using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;

namespace Ruby.RubyCode.Extensions;

public static class BattleTheme
{
    private const string MusicBus =
        "bus:/master/music";

    // ============================================================
    // VOLUME
    // ============================================================

    private const float EnglishMusicVolume = -10f;
    private const float JapaneseMusicVolume = -10f;
    private const float FanfareVolume = -11f;

    private static bool _vanillaMusicMuted;
    private static bool _vanillaStoppedByRuby;
    private static float _savedMusicBusVolume = 1f;

    private static AudioStreamPlayer? _battlePlayer;
    private static AudioStreamPlayer? _fanfarePlayer;

    private static float _currentBattleVolume =
        EnglishMusicVolume;

    public static bool IsBattleThemeActive =>
        _vanillaMusicMuted;

    // ============================================================
    // VICTORY
    // ============================================================

    private const string VictoryFanfare =
        "res://Ruby/music/53. Winner.mp3";

    private const string VictoryFanfareShort =
        "res://Ruby/music/53. Winner.mp3";

    // ============================================================
    // ENGLISH OST
    // ============================================================

    private static readonly string[] EngAct1Normal =
    [
        "res://Ruby/music/eng/2-01. This Will Be the Day (feat. Casey Lee Williams).mp3",
        "res://Ruby/music/eng/1-02. Touch the Sky.mp3"
    ];

    private static readonly string[] EngAct2Normal =
    [
        "res://Ruby/music/eng/2-01. This Will Be the Day (feat. Casey Lee Williams).mp3",
        "res://Ruby/music/eng/1-02. Touch the Sky.mp3",
        "res://Ruby/music/eng/05. Trapdoor.mp3"
    ];

    private static readonly string[] EngAct3Normal =
    [
        "res://Ruby/music/eng/1-02. Touch the Sky.mp3",
        "res://Ruby/music/eng/05. Trapdoor.mp3",
        "res://Ruby/music/eng/03. Chatterbox.mp3"
    ];

    private static readonly string[] EngAct1Elite =
    [
        "res://Ruby/music/eng/2-01. This Will Be the Day (feat. Casey Lee Williams).mp3"
    ];

    private static readonly string[] EngAct2Elite =
    [
        "res://Ruby/music/eng/2-01. This Will Be the Day (feat. Casey Lee Williams).mp3",
        "res://Ruby/music/eng/03. Chatterbox.mp3"
    ];

    private static readonly string[] EngAct3Elite =
    [
        "res://Ruby/music/eng/2-09. Red Like Roses, Pt. II (feat. Casey Lee Williams & Sandy Casey).mp3",
        "res://Ruby/music/eng/2-02. Red Like Roses (Red Trailer) [feat. Casey Lee Williams].mp3"
    ];

    private static readonly string[] EngAct1Boss =
    [
        "res://Ruby/music/eng/2-02. Red Like Roses (Red Trailer) [feat. Casey Lee Williams].mp3"
    ];

    private static readonly string[] EngAct2Boss =
    [
        "res://Ruby/music/eng/2-09. Red Like Roses, Pt. II (feat. Casey Lee Williams & Sandy Casey).mp3"
    ];

    private static readonly string[] EngAct3Boss =
    [
        "res://Ruby/music/eng/07. Guide My Way (Red Like Roses - Part III).mp3"
    ];

    // ============================================================
    // JAPANESE OST
    // ============================================================

    private static readonly string[] JpAct1Normal =
    [
        "res://Ruby/music/jp/1-02. Ties in the Battlefield.mp3",
        "res://Ruby/music/jp/1-04. Signal for Battle.mp3"
    ];

    private static readonly string[] JpAct2Normal =
    [
        "res://Ruby/music/jp/1-02. Ties in the Battlefield.mp3",
        "res://Ruby/music/jp/1-04. Signal for Battle.mp3",
        "res://Ruby/music/jp/01. Capabilities Unseen.mp3"
    ];

    private static readonly string[] JpAct3Normal =
    [
        "res://Ruby/music/jp/01. Capabilities Unseen.mp3",
        "res://Ruby/music/jp/1-10. Dangerous Lesson.mp3",
        "res://Ruby/music/jp/1-16. Pressure.mp3"
    ];

    private static readonly string[] JpAct1Elite =
    [
        "res://Ruby/music/jp/1-10. Dangerous Lesson.mp3"
    ];

    private static readonly string[] JpAct2Elite =
    [
        "res://Ruby/music/jp/1-16. Pressure.mp3"
    ];

    private static readonly string[] JpAct3Elite =
    [
        "res://Ruby/music/jp/1-03. Struggle with Fear.mp3"
    ];

    private static readonly string[] JpAct1Boss =
    [
        "res://Ruby/music/jp/1-03. Struggle with Fear.mp3"
    ];

    private static readonly string[] JpAct2Boss =
    [
        "res://Ruby/music/jp/02. The Reflection.mp3"
    ];

    private static readonly string[] JpAct3Boss =
    [
        "res://Ruby/music/jp/04. REALM.mp3"
    ];


    // ============================================================
    // OST LANGUAGE
    // ============================================================

    private static string GetOstFolder()
    {
        return RubyConfig.Ost switch
        {
            OstLanguage.Japanese => "jp",
            _ => "eng"
        };
    }

    private static float GetBattleMusicVolume()
    {
        return RubyConfig.Ost switch
        {
            OstLanguage.Japanese => JapaneseMusicVolume,
            _ => EnglishMusicVolume
        };
    }

    // ============================================================
    // VANILLA MUSIC CONTROL
    // ============================================================

    public static void StopVanillaMusicOnly()
    {
        var controller = NRunMusicController.Instance;

        if (controller == null)
            return;

        var proxy = AccessTools.Field(
            typeof(NRunMusicController),
            "_proxy")
            .GetValue(controller) as Node;

        proxy?.Call("stop_music");
        _vanillaStoppedByRuby = true;
    }

    public static void ResumeVanillaMusic()
    {
        if (!_vanillaStoppedByRuby)
            return;

        _vanillaStoppedByRuby = false;

        var controller = NRunMusicController.Instance;

        if (controller == null)
            return;

        var proxy = AccessTools.Field(
            typeof(NRunMusicController),
            "_proxy")
            .GetValue(controller) as Node;

        string? currentTrack =
            AccessTools.Field(
                typeof(NRunMusicController),
                "_currentTrack")
                .GetValue(controller) as string;

        proxy?.Call("stop_music");

        if (!string.IsNullOrEmpty(currentTrack))
        {
            proxy?.Call(
                "update_music",
                currentTrack);

            proxy?.Call(
                "update_global_parameter",
                "Progress",
                7);
        }
    }

    public static void RestoreVanillaMusic()
    {
        if (!_vanillaMusicMuted)
            return;

        if (FmodAudio.BusExists(MusicBus))
        {
            float currentBgmVolume =
                SaveManager.Instance?
                    .SettingsSave?
                    .VolumeBgm
                ?? _savedMusicBusVolume;

            FmodAudio.SetBusVolume(
                MusicBus,
                currentBgmVolume);
        }

        _vanillaMusicMuted = false;
    }

    // ============================================================
    // VOLUME SCALING
    // ============================================================

    private static float ScaleDbByBgmSetting(
        float baseVolumeDb)
    {
        float bgmSetting =
            SaveManager.Instance?
                .SettingsSave?
                .VolumeBgm
            ?? 1f;

        if (bgmSetting <= 0f)
            return -80f;

        float linearVolume =
            Mathf.DbToLinear(baseVolumeDb);

        linearVolume *= bgmSetting;

        return Mathf.LinearToDb(
            Math.Max(linearVolume, 0.0001f));
    }

    public static void RefreshCustomMusicVolumes()
    {
        SetPlayerVolume(
            _battlePlayer,
            _currentBattleVolume);

        SetPlayerVolume(
            _fanfarePlayer,
            FanfareVolume);
    }

    private static void SetPlayerVolume(
        AudioStreamPlayer? player,
        float baseVolumeDb)
    {
        if (player == null)
            return;

        if (!GodotObject.IsInstanceValid(player))
            return;

        player.VolumeDb =
            ScaleDbByBgmSetting(baseVolumeDb);
    }

    // ============================================================
    // BATTLE MUSIC
    // ============================================================

    public static void Play(
        ulong netId,
        int actIndex,
        RoomType roomType)
    {
        if (!RubyConfig.EnableCustomBattleMusic)
            return;

        if (!IsLocalPlayer(netId))
            return;

        StopBattleMusic();
        StopFanfare();

        StopVanillaMusicOnly();

        string[] pool =
            GetPool(actIndex, roomType);

        if (pool.Length == 0)
            return;

        string path =
            pool[Random.Shared.Next(pool.Length)];

        AudioStream? stream =
            GD.Load<AudioStream>(path);

        if (stream == null)
        {
            GD.PrintErr(
                $"Failed to load Ruby battle music: {path}");

            return;
        }

        if (stream is AudioStreamMP3 mp3)
        {
            mp3.Loop = true;
        }

        _currentBattleVolume =
            GetBattleMusicVolume();

        var player =
            new AudioStreamPlayer
            {
                Name = "RubyBattleMusic",
                Stream = stream,
                Bus = "Master",
                VolumeDb =
                    ScaleDbByBgmSetting(
                        _currentBattleVolume)
            };

        _battlePlayer = player;

        player.Finished += () =>
        {
            if (ReferenceEquals(
                _battlePlayer,
                player))
            {
                _battlePlayer = null;
            }

            if (GodotObject.IsInstanceValid(player))
            {
                player.QueueFree();
            }
        };

        Node? parent = NRun.Instance;

        if (parent == null)
            parent = NGame.Instance;

        if (parent == null)
        {
            _battlePlayer = null;
            player.QueueFree();
            return;
        }

        parent.AddChild(player);
        player.Play();

        GD.Print(
            $"Playing Ruby {GetOstFolder()} music: {path} " +
            $"at {_currentBattleVolume} dB");
    }

    private static void StopBattleMusic()
    {
        StopPlayer(ref _battlePlayer);
    }

    // ============================================================
    // VICTORY FANFARE
    // ============================================================

    public static void PlayVictoryFanfare(
        ulong netId,
        bool isBoss)
    {
        if (!RubyConfig.EnableCustomVictoryMusic)
            return;

        if (!IsLocalPlayer(netId))
            return;

        StopBattleMusic();
        StopFanfare();

        StopVanillaMusicOnly();

        string path =
            isBoss
                ? VictoryFanfare
                : VictoryFanfareShort;

        AudioStream? stream =
            GD.Load<AudioStream>(path);

        if (stream == null)
            return;

        var player =
            new AudioStreamPlayer
            {
                Name = "RubyVictoryFanfare",
                Stream = stream,
                Bus = "Master",
                VolumeDb =
                    ScaleDbByBgmSetting(
                        FanfareVolume)
            };

        _fanfarePlayer = player;

        player.Finished += () =>
        {
            if (ReferenceEquals(
                _fanfarePlayer,
                player))
            {
                _fanfarePlayer = null;
            }

            if (GodotObject.IsInstanceValid(player))
            {
                player.QueueFree();
            }
        };

        Node? parent = NRun.Instance;

        if (parent == null)
            parent = NGame.Instance;

        if (parent == null)
        {
            _fanfarePlayer = null;
            player.QueueFree();
            return;
        }

        parent.AddChild(player);
        player.Play();

        GD.Print(
            $"Playing Ruby victory fanfare: {path}");
    }

    private static void StopFanfare()
    {
        StopPlayer(ref _fanfarePlayer);
    }

    // ============================================================
    // CLEANUP
    // ============================================================

    public static void Stop()
    {
        StopBattleMusic();
        StopFanfare();

        ResumeVanillaMusic();

        GD.Print("Stopped all Ruby music");
    }

    private static void StopPlayer(
        ref AudioStreamPlayer? playerField)
    {
        AudioStreamPlayer? player =
            playerField;

        playerField = null;

        if (player == null)
            return;

        if (!GodotObject.IsInstanceValid(player))
            return;

        player.Stop();
        player.QueueFree();
    }

    // ============================================================
    // POOL SELECTION
    // ============================================================

    private static string[] GetPool(
        int actIndex,
        RoomType roomType)
    {
        bool japanese =
            RubyConfig.Ost == OstLanguage.Japanese;

        if (roomType == RoomType.Boss)
        {
            return (japanese, actIndex) switch
            {
                (false, 1) => EngAct1Boss,
                (false, 2) => EngAct2Boss,
                (false, _) => EngAct3Boss,

                (true, 1) => JpAct1Boss,
                (true, 2) => JpAct2Boss,
                (true, _) => JpAct3Boss
            };
        }

        if (roomType == RoomType.Elite)
        {
            return (japanese, actIndex) switch
            {
                (false, 1) => EngAct1Elite,
                (false, 2) => EngAct2Elite,
                (false, _) => EngAct3Elite,

                (true, 1) => JpAct1Elite,
                (true, 2) => JpAct2Elite,
                (true, _) => JpAct3Elite
            };
        }

        return (japanese, actIndex) switch
        {
            (false, 1) => EngAct1Normal,
            (false, 2) => EngAct2Normal,
            (false, _) => EngAct3Normal,

            (true, 1) => JpAct1Normal,
            (true, 2) => JpAct2Normal,
            (true, _) => JpAct3Normal
        };
    }

    private static bool IsLocalPlayer(
        ulong netId)
    {
        return RunManager.Instance != null
            && RunManager.Instance.NetService != null
            && netId ==
                RunManager.Instance.NetService.NetId;
    }
}

// ================================================================
// PROCEED CLEANUP
// ================================================================

[HarmonyPatch(
    typeof(NProceedButton),
    "OnRelease")]
public static class StopRubyMusicOnProceedPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        BattleTheme.Stop();
    }
}

// ================================================================
// MAIN MENU RESTORE
// ================================================================

[HarmonyPatch(
    typeof(NMainMenu),
    "_Ready")]
public static class RestoreMusicOnMainMenuPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        BattleTheme.Stop();
    }
}

// ================================================================
// BGM SLIDER SYNC
// ================================================================

[HarmonyPatch(
    typeof(NAudioManager),
    nameof(NAudioManager.SetBgmVol))]
public static class KeepBgmMutedPatch
{
    [HarmonyPostfix]
    public static void Postfix(float __0)
    {
        BattleTheme.RefreshCustomMusicVolumes();
    }
}