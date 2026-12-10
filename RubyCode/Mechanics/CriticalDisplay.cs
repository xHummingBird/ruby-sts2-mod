using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Powers;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Mechanics;

public partial class CriticalDisplay : Control
{
    public static CriticalDisplay? Instance
    {
        get;
        private set;
    }

    private const string ScenePath =
        "res://Ruby/scenes/critical_display.tscn";

    private const int MaxCritical = 100;

    // =========================================================================
    // POSITION
    // =========================================================================

    private static readonly Vector2 DisplayPosition =
        new(-45f, 70f);

    private static readonly Vector2 LabelPositionOffset =
        new(1f, 12f);

    private static readonly Vector2 HoverTipOffset =
        new(-10f, -370f);

    // =========================================================================
    // TEXTURE
    // =========================================================================

    private static readonly Texture2D CriticalTexture =
        GD.Load<Texture2D>(
            "res://Ruby/images/charui/crit_ui.png");

    // =========================================================================
    // COLORS
    // =========================================================================

    private static readonly Color CriticalColor =
        Colors.White;

    // =========================================================================
    // FIELDS
    // =========================================================================

    private Control? _display;
    private TextureRect? _overlay;
    private RichTextLabel? _criticalLabel;

    private Player? _player;

    private IHoverTip? _criticalHoverTip;

    private int _lastCritical =
        int.MinValue;

    // =========================================================================
    // READY
    // =========================================================================

    public override void _Ready()
    {
        Instance = this;

        Name =
            "RubyCriticalDisplay";

        MouseFilter =
            MouseFilterEnum.Pass;

        CallDeferred(
            nameof(Setup));
    }

    // =========================================================================
    // SETUP
    // =========================================================================

    private async void Setup()
    {
        if (!IsInsideTree())
            return;

        for (int i = 0; i < 60; i++)
        {
            var state =
                CombatManager.Instance?
                    .DebugOnlyGetState();

            Player? player =
                state?.Players.FirstOrDefault(
                    currentPlayer =>
                        LocalContext.IsMe(currentPlayer));

            if (player != null)
            {
                if (player.Character
                    is not Character.Ruby)
                {
                    QueueFree();
                    return;
                }

                _player = player;
                break;
            }

            SceneTree? tree =
                GetTree();

            if (tree == null)
                return;

            await ToSignal(
                tree,
                SceneTree.SignalName.ProcessFrame);
        }

        if (_player == null)
        {
            QueueFree();
            return;
        }

        PackedScene? scene =
            GD.Load<PackedScene>(
                ScenePath);

        if (scene == null)
        {
            GD.PushError(
                $"[Ruby Critical] Failed to load {ScenePath}");

            QueueFree();
            return;
        }

        _display =
            scene.Instantiate<Control>();

        AddChild(
            _display);

        _display.SetAnchorsPreset(
            LayoutPreset.BottomLeft);

        _display.Position =
            DisplayPosition;

        GetSceneNodes();

        if (!ValidateRequiredNodes())
        {
            QueueFree();
            return;
        }

        ConfigureDisplay();
        ConfigureLabel();
        ConfigureHoverTip();

        ResetDisplayState();
        UpdateDisplay();
    }

    // =========================================================================
    // SCENE NODES
    // =========================================================================

    private void GetSceneNodes()
    {
        if (_display == null)
            return;

        _overlay =
            _display.GetNodeOrNull<TextureRect>(
                "Overlay");

        _criticalLabel =
            _display.GetNodeOrNull<RichTextLabel>(
                "RichTextLabel");
    }

    private bool ValidateRequiredNodes()
    {
        bool valid =
            _display != null &&
            _overlay != null &&
            _criticalLabel != null;

        if (!valid)
        {
            GD.PushError(
                "[Ruby Critical] critical_display.tscn must " +
                "contain Overlay and RichTextLabel.");
        }

        return valid;
    }

    // =========================================================================
    // DISPLAY CONFIGURATION
    // =========================================================================

    private void ConfigureDisplay()
    {
        if (_display == null ||
            _overlay == null)
        {
            return;
        }

        _display.MouseFilter =
            MouseFilterEnum.Stop;

        _overlay.Texture =
            CriticalTexture;

        _overlay.Visible =
            true;

        _overlay.MouseFilter =
            MouseFilterEnum.Ignore;

        _display.MouseEntered +=
            OnCriticalHovered;

        _display.MouseExited +=
            OnCriticalUnhovered;
    }

    // =========================================================================
    // LABEL CONFIGURATION
    // =========================================================================

    private void ConfigureLabel()
    {
        if (_criticalLabel == null)
            return;

        _criticalLabel.Visible =
            true;

        _criticalLabel.MouseFilter =
            MouseFilterEnum.Ignore;

        Font? font =
            GD.Load<Font>(
                "res://themes/kreon_bold_shared.tres");

        if (font != null)
        {
            _criticalLabel.AddThemeFontOverride(
                "font",
                font);

            _criticalLabel.AddThemeFontOverride(
                "normal_font",
                font);
        }

        _criticalLabel.AddThemeFontSizeOverride(
            "normal_font_size",
            18
            );

        _criticalLabel.AddThemeColorOverride(
            "default_color",
            CriticalColor);

        _criticalLabel.AddThemeColorOverride(
            "font_outline_color",
            new Color(
                0.03f,
                0.03f,
                0.03f));

        _criticalLabel.AddThemeConstantOverride(
            "outline_size",
            7);

        _criticalLabel.BbcodeEnabled =
            true;

        _criticalLabel.FitContent =
            true;

        _criticalLabel.Position +=
            LabelPositionOffset;

        _criticalLabel.PivotOffset =
            _criticalLabel.Size / 2f;
    }

    // =========================================================================
    // HOVER TIP
    // =========================================================================

    private void ConfigureHoverTip()
    {
        _criticalHoverTip =
            RubyStaticHoverTips.Critical;
    }

    private void OnCriticalHovered()
    {
        if (_display == null ||
            _criticalHoverTip == null)
        {
            return;
        }

        NHoverTipSet.Clear();

        Control? tip =
            NHoverTipSet.CreateAndShow(
                _display,
                _criticalHoverTip);

        if (tip == null)
            return;

        tip.GlobalPosition =
            _display.GlobalPosition +
            HoverTipOffset;

        tip.MouseFilter =
            MouseFilterEnum.Ignore;
    }

    private void OnCriticalUnhovered()
    {
        if (_display == null)
            return;

        NHoverTipSet.Remove(
            _display);
    }

    // =========================================================================
    // GAIN ANIMATION
    // =========================================================================

    private void PlayGainAnimation()
    {
        if (_criticalLabel == null)
            return;

        _criticalLabel.PivotOffset =
            _criticalLabel.Size / 2f;

        _criticalLabel.Scale =
            Vector2.One;

        Tween tween =
            CreateTween();

        tween.SetParallel();

        tween.TweenProperty(
            _criticalLabel,
            "scale",
            new Vector2(1.35f, 1.35f),
            0.08f);

        tween.TweenProperty(
            _criticalLabel,
            "scale",
            Vector2.One,
            0.12f)
            .SetDelay(0.08f);
    }

    // =========================================================================
    // UPDATE
    // =========================================================================

    public override void _Process(
        double delta)
    {
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (_player == null ||
            _criticalLabel == null)
        {
            return;
        }

        int critical =
            GetPersistentCriticalChance();

        critical =
            Mathf.Clamp(
                critical,
                0,
                MaxCritical);

        if (critical == _lastCritical)
            return;

        SetCriticalDisplay(
            critical);
    }

    // =========================================================================
    // CRITICAL CHANCE
    // =========================================================================

    private int GetPersistentCriticalChance()
    {
        if (_player == null)
            return 10;

        RubyRelicBase? relic =
            _player.Relics
                .OfType<RubyRelicBase>()
                .FirstOrDefault();

        return relic?.CurrentCritChance ?? 10;
    }

    // =========================================================================
    // SET CRITICAL DISPLAY
    // =========================================================================

    private void SetCriticalDisplay(
        int critical)
    {
        int previous =
            _lastCritical;

        _lastCritical =
            Mathf.Clamp(
                critical,
                0,
                MaxCritical);

        // Animate only when Critical Chance increases.
        // Do not animate during initial setup or after a reset.
        if (previous != int.MinValue &&
            _lastCritical > previous)
        {
            PlayGainAnimation();
        }

        if (_overlay == null ||
            _criticalLabel == null)
        {
            return;
        }

        _overlay.Texture =
            CriticalTexture;

        _overlay.Visible =
            true;

        _criticalLabel.Visible =
            true;

        _criticalLabel.AddThemeColorOverride(
            "default_color",
            CriticalColor);

        _criticalLabel.Text =
            $"[center]{_lastCritical}[/center]";
    }

    // =========================================================================
    // RESET
    // =========================================================================

    private void ResetDisplayState()
    {
        _lastCritical =
            int.MinValue;

        if (_overlay != null)
        {
            _overlay.Texture =
                CriticalTexture;

            _overlay.Visible =
                true;
        }

        if (_criticalLabel != null)
        {
            _criticalLabel.Visible =
                true;

            _criticalLabel.Scale =
                Vector2.One;

            _criticalLabel.AddThemeColorOverride(
                "default_color",
                CriticalColor);

            _criticalLabel.Text =
                "[center]10[/center]";
        }
    }

    // =========================================================================
    // CLEANUP
    // =========================================================================

    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance =
                null;
        }

        if (_display != null)
        {
            _display.MouseEntered -=
                OnCriticalHovered;

            _display.MouseExited -=
                OnCriticalUnhovered;

            NHoverTipSet.Remove(
                _display);
        }

        _criticalHoverTip =
            null;

        _player =
            null;

        _overlay =
            null;

        _criticalLabel =
            null;

        _display =
            null;
    }
}

// =========================================================================
// ENERGY COUNTER PATCH
// =========================================================================

[HarmonyPatch(
    typeof(NEnergyCounter),
    nameof(NEnergyCounter._Ready))]
public static class RubyCriticalDisplayOverlayPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        NEnergyCounter __instance)
    {
        if (__instance == null)
            return;

        if (!GodotObject.IsInstanceValid(
            __instance))
        {
            return;
        }

        var state =
            CombatManager.Instance?
                .DebugOnlyGetState();

        Player? player =
            state?.Players.FirstOrDefault(
                currentPlayer =>
                    LocalContext.IsMe(currentPlayer));

        if (player?.Character
            is not Character.Ruby)
        {
            return;
        }

        if (__instance
            .GetNodeOrNull<CriticalDisplay>(
                "CriticalDisplay") != null)
        {
            return;
        }

        __instance.AddChild(
            new CriticalDisplay
            {
                Name =
                    "CriticalDisplay"
            });
    }
}