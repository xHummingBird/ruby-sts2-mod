using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Character;

public class Ruby : PlaceholderCharacterModel
{
    public const string CharacterId = "Ruby";

    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;

    public override CharacterGender Gender =>
        CharacterGender.Feminine;

    public override int StartingHp => 71;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<CrescentRose>()
    ];

    public override CardPoolModel CardPool =>
        ModelDb.CardPool<RubyCardPool>();

    public override RelicPoolModel RelicPool =>
        ModelDb.RelicPool<RubyRelicPool>();

    public override PotionPoolModel PotionPool =>
        ModelDb.PotionPool<RubyPotionPool>();

    // =========================================================================
    // CHARACTER UI
    // =========================================================================

    public override Control CustomIcon
    {
        get
        {
            var icon =
                NodeFactory<Control>.CreateFromResource(
                    CustomIconTexturePath);

            icon.SetAnchorsAndOffsetsPreset(
                Control.LayoutPreset.FullRect);

            return icon;
        }
    }
    
    public override CustomEnergyCounter? CustomEnergyCounter =>
        new(
            EnergyCounterPaths,
            new Color(0.2f, 0.2f, 0.2f),
            new Color(1f, 1f, 1f));
    
    private string EnergyCounterPaths(int i)
    {
        return i switch
        {
            1 => "charui/big_energy.png".ImagePath(),
            _ => "charui/blank.png".ImagePath()
        };
    }

    public override string CustomIconTexturePath =>
        "character_icon_ruby.png".CharacterUiPath();

    public override string CustomCharacterSelectIconPath =>
        "char_select_ruby.png".CharacterUiPath();

    public override string CustomCharacterSelectLockedIconPath =>
        "char_select_char_name_locked.png".CharacterUiPath();
    
    public override string CustomCharacterSelectBg =>
        "res://Ruby/images/charui/char_selection_bg_ruby.tscn";

    public override string CustomMapMarkerPath =>
        "map_marker_ruby.png".CharacterUiPath();
    
    public override string CharacterSelectSfx =>
        RubyConfig.Voice switch
        {
            VoiceLanguage.Japanese => "res://Ruby/sounds/jp/run_start.wav",
            _ => "res://Ruby/sounds/eng/run_start.wav"
        };

    // =========================================================================
    // CHARACTER VISUALS
    // =========================================================================

    private const string CustomVisualScenePath =
        "res://Ruby/scenes/ruby.tscn";

    public override NCreatureVisuals? CreateCustomVisuals()
    {
        return NodeFactory<NCreatureVisuals>.CreateFromScene(
            CustomVisualScenePath);
    }

    // =========================================================================
    // ANIMATION
    // =========================================================================

    /// <summary>
    /// Converts normal STS2 animation triggers to Ruby's animation names.
    /// </summary>
    public string GetAnimationName(string trigger)
    {
        return trigger.ToLowerInvariant() switch
        {
            "hit" => "hurt",
            "hurt" => "hurt",
            "idle" or "idle_loop" => "idle",
            "attack" => "attack_ruby",
            "block" => "block",
            "dash" => "dash",
            "retreat" => "retreat",
            "dead" => "die",
            "die" => "die",
            _ => trigger
        };
    }

    public (
        float total,
        float[] impacts
    ) PlayAnimation(
        Creature creature,
        string trigger)
    {
        if (creature == null ||
            string.IsNullOrEmpty(trigger))
        {
            return (
                0f,
                Array.Empty<float>());
        }

        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(creature);

        if (node?.Visuals == null)
        {
            return (
                0f,
                Array.Empty<float>());
        }

        var animPlayer =
            node.Visuals.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer == null)
        {
            return (
                0f,
                Array.Empty<float>());
        }

        string animationName =
            GetAnimationName(trigger);

        if (!animPlayer.HasAnimation(animationName))
        {
            return (
                0f,
                Array.Empty<float>());
        }

        var animation =
            animPlayer.GetAnimation(animationName);

        animPlayer.SpeedScale = 1f;
        animPlayer.Play(animationName);

        if (animationName != "die")
        {
            string idleAnimation =
                GetAnimationName("idle");

            if (animationName != idleAnimation &&
                animPlayer.HasAnimation(idleAnimation))
            {
                animPlayer.Queue(idleAnimation);
            }
        }

        return (
            (float)animation.Length,
            Array.Empty<float>());
    }

    // =========================================================================
    // AUTOMATIC ANIMATION TRIGGERS
    // =========================================================================

    [HarmonyPatch(
        typeof(NCreature),
        nameof(NCreature.SetAnimationTrigger))]
    public static class NCreatureSetTriggerPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(
            NCreature __instance,
            string trigger)
        {
            if (__instance.Entity?
                    .Player?
                    .Character
                is Ruby character)
            {
                character.PlayAnimation(
                    __instance.Entity,
                    trigger);

                return false;
            }

            return true;
        }
    }
    
    [HarmonyPatch(
        typeof(NCharacterSelectScreen),
        "InitCharacterButtons")]
    public static class RubyCharacterSelectDebugPatch
    {
        [HarmonyPrefix]
        public static void Prefix()
        {
            GD.Print(
                "===== RUBY CHARACTER SELECT DEBUG =====");

            foreach (var character in ModelDb.AllCharacters)
            {
                GD.Print(
                    $"Character: {character.Id} | " +
                    $"Type: {character.GetType().FullName}");
            }

            GD.Print(
                "=======================================");
        }
    }
}

