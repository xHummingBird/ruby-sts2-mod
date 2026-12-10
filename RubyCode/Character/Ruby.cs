using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Cards;
using Ruby.RubyCode.Cards.Basic;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Character;

public class Ruby : PlaceholderCharacterModel
{
    public const string CharacterId = "Ruby";

    public static readonly Color Color = new("ffffff");

    private Vector2? _originalPosition;

    // Set this to false if Ruby's original sprite faces left.
    private const bool SpriteFacesRight = true;

    public override Color NameColor => Color;

    public override CharacterGender Gender =>
        CharacterGender.Neutral;

    public override int StartingHp => 70;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeGun>(),
        ModelDb.Card<StrikeGun>(),
        ModelDb.Card<StrikeScythe>(),
        ModelDb.Card<StrikeScythe>(),
        ModelDb.Card<LunarEdge>(),
        ModelDb.Card<DustRound>(),
        ModelDb.Card<DefendRuby>(),
        ModelDb.Card<DefendRuby>(),
        ModelDb.Card<DefendRuby>(),
        ModelDb.Card<DefendRuby>(),
        ModelDb.Card<DefendRuby>()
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
    
    public override string CustomRestSiteAnimPath =>
        "res://Ruby/scenes/ruby_rest_site.tscn";
    public override string CustomMerchantAnimPath =>
        "res://Ruby/scenes/ruby_merchant.tscn";

    public override string CharacterSelectSfx =>
        RubyConfig.Voice switch
        {
            VoiceLanguage.Japanese =>
                "res://Ruby/sounds/jp/run_start.wav",

            _ =>
                "res://Ruby/sounds/eng/run_start.wav"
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
    // ANIMATION NAMES
    // =========================================================================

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
            "victory_before" => "victory_before",
            "victory" => "victory",
            "dead" => "die",
            "die" => "die",
            _ => trigger
        };
    }

    // =========================================================================
    // ANIMATION
    // =========================================================================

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

        if (animationName != "die" &&
            animationName != "victory_before" &&
            animationName != "victory")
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
// VFX
// =========================================================================

    public Node2D? PlayVfxOnTarget(
        Creature target,
        string path,
        string animName)
    {
        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (targetNode?.Visuals == null)
            return null;

        var scene =
            GD.Load<PackedScene>(path);

        if (scene == null)
            return null;

        var vfx =
            scene.Instantiate<Node2D>();

        targetNode.Visuals.AddChild(vfx);
        vfx.Position = Vector2.Zero;

        var animPlayer =
            vfx.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer != null &&
            animPlayer.HasAnimation(animName))
        {
            animPlayer.SpeedScale = 1f;
            animPlayer.Play(animName);
        }

        return vfx;
    }
    
    // =========================================================================
    // DASH TO
    // =========================================================================

    public async Task DashTo(
        Creature player,
        Creature target,
        float durationSeconds = 0.3f,
        float distance = 200f,
        bool dashBehind = false,
        string? overrideAnim = "dash")
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(player);

        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (node == null ||
            targetNode == null)
        {
            return;
        }

        if (!_originalPosition.HasValue)
            _originalPosition = node.Position;

        if (!string.IsNullOrEmpty(overrideAnim))
        {
            PlayAnimation(
                player,
                overrideAnim);
        }

        bool playerIsLeftOfTarget =
            node.Position.X <
            targetNode.Position.X;

        Vector2 offsetDirection =
            playerIsLeftOfTarget
                ? Vector2.Left
                : Vector2.Right;

        if (dashBehind)
            offsetDirection = -offsetDirection;

        Vector2 targetPosition =
            targetNode.Position +
            offsetDirection * distance;

        if (durationSeconds <= 0f)
        {
            node.Position = targetPosition;
            return;
        }

        var tween = node.CreateTween();

        tween.TweenProperty(
                node,
                "position",
                targetPosition,
                durationSeconds)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        await node.ToSignal(
            tween,
            Tween.SignalName.Finished);
    }
    
    // =========================================================================
// PROJECTILE
// =========================================================================

    public async Task<Node2D?> PlayProjectile(
        Creature source,
        Creature target,
        string animationName,
        Vector2? spawnOffset = null,
        float stopDistance = 0f,
        float duration = 0.3f,
        bool faceTarget = false)
    {
        var sourceNode =
            NCombatRoom.Instance?
                .GetCreatureNode(source);

        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (sourceNode == null ||
            targetNode == null)
            return null;

        var scene =
            GD.Load<PackedScene>(
                "res://Ruby/scenes/vfx.tscn");

        if (scene == null)
            return null;

        var projectile =
            scene.Instantiate<Node2D>();

        NCombatRoom.Instance!.AddChild(projectile);

        Vector2 startPos =
            sourceNode.GlobalPosition +
            (spawnOffset ?? Vector2.Zero);

        Vector2 targetPos =
            targetNode.GlobalPosition;

        Vector2 direction =
            (targetPos - startPos).Normalized();

        Vector2 endPos =
            targetPos - direction * stopDistance;

        projectile.GlobalPosition = startPos;

        if (faceTarget)
            projectile.GlobalRotation = direction.Angle();

        var animPlayer =
            projectile.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer != null &&
            animPlayer.HasAnimation(animationName))
        {
            animPlayer.Play(animationName);
        }

        var tween = projectile.CreateTween();

        tween.TweenProperty(
                projectile,
                "global_position",
                endPos,
                duration)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        await projectile.ToSignal(
            tween,
            Tween.SignalName.Finished);

        return projectile;
    }

    // =========================================================================
    // RETREAT
    // =========================================================================

    public async Task Retreat(
        Creature player,
        string? animation = "retreat",
        bool goIdle = true,
        float duration = 0.3f)
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(player);

        if (node == null ||
            !_originalPosition.HasValue)
        {
            return;
        }

        if (!string.IsNullOrEmpty(animation))
        {
            PlayAnimation(
                player,
                animation);
        }

        if (duration <= 0f)
        {
            node.Position =
                _originalPosition.Value;
        }
        else
        {
            var tween = node.CreateTween();

            tween.TweenProperty(
                    node,
                    "position",
                    _originalPosition.Value,
                    duration)
                .SetTrans(Tween.TransitionType.Quad)
                .SetEase(Tween.EaseType.InOut);

            await node.ToSignal(
                tween,
                Tween.SignalName.Finished);
        }

        _originalPosition = null;

        if (node.Visuals != null)
            node.Visuals.Position = Vector2.Zero;

        if (goIdle)
        {
            PlayAnimation(
                player,
                "idle");
        }
    }

    // =========================================================================
    // ORIGINAL POSITION MANAGEMENT
    // =========================================================================

    public void RememberCombatPosition(
        Creature creature)
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(creature);

        if (node == null)
            return;

        if (!_originalPosition.HasValue)
            _originalPosition = node.Position;
    }

    public void ForgetCombatPosition()
    {
        _originalPosition = null;
    }

    public Vector2? GetOriginalCombatPosition()
    {
        return _originalPosition;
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

    // =========================================================================
    // DEATH ANIMATION
    // =========================================================================

    [HarmonyPatch(
        typeof(NCreature),
        nameof(NCreature.StartDeathAnim))]
    public static class RubyStartDeathAnimPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            NCreature __instance,
            ref float __result)
        {
            if (__instance.Entity?
                    .Player?
                    .Character
                is not Ruby character)
            {
                return;
            }
            
            BattleTheme.Stop();
            
            var animation =
                character.PlayAnimation(
                    __instance.Entity,
                    "die");

            __result =
                animation.total > 0f
                    ? animation.total
                    : 1.5f;
        }
    }

    // =========================================================================
    // VICTORY ANIMATION
    // =========================================================================

    [HarmonyPatch(
        typeof(Hook),
        nameof(Hook.AfterCombatVictory))]
    public static class RubyVictoryAnimationPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            IRunState runState,
            CombatState? combatState)
        {
            var creatures =
                combatState?
                    .Creatures?
                    .Where(creature =>
                        creature.IsPlayer);

            if (creatures == null)
                return;

            foreach (var creature in creatures)
            {
                if (creature.Player?.Character
                    is not Ruby character)
                {
                    continue;
                }

                var node =
                    NCombatRoom.Instance?
                        .GetCreatureNode(creature);

                var animPlayer =
                    node?
                        .Visuals?
                        .GetNodeOrNull<AnimationPlayer>(
                            "AnimationPlayer");

                if (animPlayer == null)
                    continue;

                animPlayer.SpeedScale = 1f;

                string victoryBefore =
                    character.GetAnimationName(
                        "victory_before");

                string victory =
                    character.GetAnimationName(
                        "victory");

                if (animPlayer.HasAnimation(
                        victoryBefore))
                {
                    AudioHelper.PlayRandomVictory();
                    animPlayer.Play(
                        victoryBefore);

                    if (animPlayer.HasAnimation(
                            victory))
                    {
                        animPlayer.Queue(
                            victory);
                    }
                }
                else if (animPlayer.HasAnimation(
                             victory))
                {
                    animPlayer.Play(
                        victory);
                }
            }
        }
    }

    // =========================================================================
    // DAMAGE ANIMATION
    // =========================================================================

    [HarmonyPatch(
        typeof(Hook),
        nameof(Hook.AfterDamageReceived))]
    public static class RubyDamageAnimationPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            Creature target,
            DamageResult result,
            ValueProp props,
            Creature? dealer)
        {
            if (target.Player?.Character
                is not Ruby character)
            {
                return;
            }

            if (dealer == null ||
                dealer.Side != CombatSide.Enemy)
            {
                return;
            }

            if (props.HasFlag(
                    ValueProp.SkipHurtAnim) ||
                props.HasFlag(
                    ValueProp.Unpowered))
            {
                return;
            }

            if (result.WasFullyBlocked &&
                result.BlockedDamage > 0)
            {
                character.PlayAnimation(
                    target,
                    "block");

                return;
            }

            if (result.UnblockedDamage <= 0 ||
                target.IsDead)
            {
                return;
            }

            character.PlayAnimation(
                target,
                "hit");
            
            if (target.CurrentHp < 20)
            {
                AudioHelper
                    .PlayRandomDamagedCritical();
            }
            else if (result.UnblockedDamage < 10)
            {
                AudioHelper
                    .PlayRandomDamaged();
            }
            else
            {
                AudioHelper
                    .PlayRandomDamagedHigh();
            }
        }
    }
}