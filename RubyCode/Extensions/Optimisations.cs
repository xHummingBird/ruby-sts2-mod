using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace Ruby.RubyCode.Extensions;

public static class RubyAssets
{
    private static PackedScene? _rubyScene;
    private static PackedScene? _vfxScene;

    private const string RubyScenePath = "res://Ruby/scenes/ruby.tscn";
    private const string VfxPath = "res://Ruby/scenes/vfx.tscn";
    
    
    public static bool IsRubyInRun(IRunState runState)
    {
        return runState?.Players?.Any(
            p => p?.Character is Ruby.RubyCode.Character.Ruby
        ) ?? false;
    }

    public static PackedScene? RubyScene
    {
        get
        {
            _rubyScene = LoadOrReload(_rubyScene, RubyScenePath, "Ruby scene");
            return _rubyScene;
        }
    }

    public static PackedScene? VfxScene
    {
        get
        {
            _vfxScene = LoadOrReload(_vfxScene, VfxPath, "VFX");
            return _vfxScene;
        }
    }
    
    private static PackedScene? LoadOrReload(PackedScene? cachedScene, string path, string label)
    {
        if (cachedScene != null && GodotObject.IsInstanceValid(cachedScene))
            return cachedScene;

        GD.Print($"RubyAssets: Loading {label} from {path}");

        var scene = GD.Load<PackedScene>(path);

        if (scene == null)
        {
            GD.PrintErr($"RubyAssets: FAILED to load {label}: {path}");
            return null;
        }

        GD.Print($"RubyAssets: Loaded {label}");
        return scene;
    }

    public static void EnsurePreloaded()
    {
        _ = RubyScene;
        _ = VfxScene;

        GD.Print("RubyAssets: EnsurePreloaded finished");
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterActEntered))]
public static class RubyAfterActEnteredPreloadPatch
{
    [HarmonyPrefix]
    public static void Prefix(IRunState runState)
    {
        // var player = runState?.Players?.FirstOrDefault();
        //
        // if (player?.Character is not Character.Ruby)
        //     return;
        if (!RubyAssets.IsRubyInRun(runState))
            return;
        
        GD.Print("AfterActEntered: Ruby detected → preloading");

        RubyAssets.EnsurePreloaded();
    }
}


[HarmonyPatch(typeof(Hook), nameof(Hook.AfterRoomEntered))]
public static class RubyAfterRoomEnteredPreloadPatch
{
    [HarmonyPrefix]
    public static void Prefix(IRunState runState, AbstractRoom room)
    {
        // var player = runState?.Players?.FirstOrDefault();
        //
        // if (player?.Character is not Character.Ruby)
        //     return;
        if (!RubyAssets.IsRubyInRun(runState))
            return;
        
        GD.Print($"AfterRoomEntered: Ruby detected → preloading. Room = {room.GetType().Name}");

        RubyAssets.EnsurePreloaded();
    }
}
