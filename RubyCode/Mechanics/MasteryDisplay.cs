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

namespace Ruby.RubyCode.Mechanics;

public partial class MasteryDisplay : Control
{
    public static MasteryDisplay? Instance
    {
        get;
        private set;
    }

    private const string ScenePath =
        "res://Ruby/scenes/mastery_display.tscn";

    private const int MaxMastery = 100;

    // =========================================================================
    // POSITION
    // =========================================================================

    private static readonly Vector2 DisplayPosition =
        new(-45f, -55f);

    private static readonly Vector2 LabelPositionOffset =
        new(1f, 10f);

    private static readonly Vector2 HoverTipOffset =
        new(-10f, -550f);

    // =========================================================================
    // TEXTURE
    // =========================================================================

    private static readonly Texture2D MasteryTexture =
        GD.Load<Texture2D>(
            "res://Ruby/images/charui/mastery_ui.png");

    // =========================================================================
    // COLORS
    // =========================================================================

    private static readonly Color NormalMasteryColor =
        Colors.White;

    private static readonly Color FullMasteryColor =
        new("ff4040");

    // =========================================================================
    // FIELDS
    // =========================================================================

    private Control? _display;
    private TextureRect? _overlay;
    private RichTextLabel? _masteryLabel;

    private Player? _player;

    private IHoverTip? _masteryHoverTip;

    private int _lastMastery =
        int.MinValue;

    // =========================================================================
    // READY
    // =========================================================================

    public override void _Ready()
    {
        Instance = this;

        Name =
            "RubyMasteryDisplay";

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

        // Wait for the local combat player.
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
                $"[Ruby Mastery] Failed to load {ScenePath}");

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

        _masteryLabel =
            _display.GetNodeOrNull<RichTextLabel>(
                "RichTextLabel");
    }

    private bool ValidateRequiredNodes()
    {
        bool valid =
            _display != null &&
            _overlay != null &&
            _masteryLabel != null;

        if (!valid)
        {
            GD.PushError(
                "[Ruby Mastery] mastery_display.tscn must " +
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
            MasteryTexture;

        _overlay.Visible =
            true;

        _overlay.MouseFilter =
            MouseFilterEnum.Ignore;

        _display.MouseEntered +=
            OnMasteryHovered;

        _display.MouseExited +=
            OnMasteryUnhovered;
    }

    // =========================================================================
    // LABEL CONFIGURATION
    // =========================================================================

    private void ConfigureLabel()
    {
        if (_masteryLabel == null)
            return;

        _masteryLabel.Visible =
            true;

        _masteryLabel.MouseFilter =
            MouseFilterEnum.Ignore;

        Font? font =
            GD.Load<Font>(
                "res://themes/kreon_bold_shared.tres");

        if (font != null)
        {
            _masteryLabel.AddThemeFontOverride(
                "font",
                font);

            _masteryLabel.AddThemeFontOverride(
                "normal_font",
                font);
        }

        _masteryLabel.AddThemeFontSizeOverride(
            "normal_font_size",
            22);

        _masteryLabel.AddThemeColorOverride(
            "default_color",
            NormalMasteryColor);

        _masteryLabel.AddThemeColorOverride(
            "font_outline_color",
            new Color(
                0.03f,
                0.03f,
                0.03f));

        _masteryLabel.AddThemeConstantOverride(
            "outline_size",
            7);

        _masteryLabel.BbcodeEnabled =
            true;

        _masteryLabel.FitContent =
            true;

        _masteryLabel.Position +=
            LabelPositionOffset;

        _masteryLabel.PivotOffset =
            _masteryLabel.Size / 2f;
    }

    // =========================================================================
    // HOVER TIP
    // =========================================================================

    private void ConfigureHoverTip()
    {
        _masteryHoverTip =
            RubyStaticHoverTips.CrescentMastery;
    }

    private void OnMasteryHovered()
    {
        if (_display == null ||
            _masteryHoverTip == null)
        {
            return;
        }

        NHoverTipSet.Clear();

        Control? tip =
            NHoverTipSet.CreateAndShow(
                _display,
                _masteryHoverTip);

        if (tip == null)
            return;

        tip.GlobalPosition =
            _display.GlobalPosition +
            HoverTipOffset;

        tip.MouseFilter =
            MouseFilterEnum.Ignore;
    }

    private void OnMasteryUnhovered()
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
        if (_masteryLabel == null)
            return;

        _masteryLabel.PivotOffset =
            _masteryLabel.Size / 2f;

        _masteryLabel.Scale =
            Vector2.One;

        Tween tween =
            CreateTween();

        tween.SetParallel();

        tween.TweenProperty(
            _masteryLabel,
            "scale",
            new Vector2(1.35f, 1.35f),
            0.08f);

        tween.TweenProperty(
            _masteryLabel,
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
            _masteryLabel == null)
        {
            return;
        }

        int mastery =
            CrescentMasteryManager.GetMastery(_player);

        if (mastery == _lastMastery)
            return;

        SetMasteryDisplay(mastery);
    }

    // =========================================================================
    // SET MASTERY DISPLAY
    // =========================================================================

    private void SetMasteryDisplay(
        int mastery)
    {
        int previous =
            _lastMastery;

        _lastMastery =
            Mathf.Clamp(
                mastery,
                0,
                MaxMastery);

        // Animate only when Mastery increases.
        // Do not animate during initial setup.
        if (previous != int.MinValue &&
            _lastMastery > previous)
        {
            PlayGainAnimation();
        }

        if (_overlay == null ||
            _masteryLabel == null)
        {
            return;
        }

        _overlay.Texture =
            MasteryTexture;

        _overlay.Visible =
            true;

        _masteryLabel.Visible =
            true;

        // =============================================================
        // MASTERY COLOR
        // =============================================================

        _masteryLabel.AddThemeColorOverride(
            "default_color",
            _lastMastery >= MaxMastery
                ? FullMasteryColor
                : NormalMasteryColor);

        // =============================================================
        // NUMBER
        // =============================================================

        _masteryLabel.Text =
            $"[center]{_lastMastery}[/center]";
    }

    // =========================================================================
    // RESET
    // =========================================================================

    private void ResetDisplayState()
    {
        _lastMastery =
            int.MinValue;

        if (_overlay != null)
        {
            _overlay.Texture =
                MasteryTexture;

            _overlay.Visible =
                true;
        }

        if (_masteryLabel != null)
        {
            _masteryLabel.Visible =
                true;

            _masteryLabel.Scale =
                Vector2.One;

            _masteryLabel.AddThemeColorOverride(
                "default_color",
                NormalMasteryColor);

            _masteryLabel.Text =
                "[center]0[/center]";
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
                OnMasteryHovered;

            _display.MouseExited -=
                OnMasteryUnhovered;

            NHoverTipSet.Remove(
                _display);
        }

        _masteryHoverTip =
            null;

        _player =
            null;

        _overlay =
            null;

        _masteryLabel =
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
public static class RubyMasteryDisplayOverlayPatch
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
            .GetNodeOrNull<MasteryDisplay>(
                "MasteryDisplay") != null)
        {
            return;
        }

        __instance.AddChild(
            new MasteryDisplay
            {
                Name =
                    "MasteryDisplay"
            });
    }
}