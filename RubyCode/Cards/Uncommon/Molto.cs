using System.Diagnostics;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Uncommon;

public class Molto() : RubyCard(
    2,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override bool ShouldGlowGoldInternal =>
        RubyEnhancementManager.IsEnhanced(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move),
        new HitCountVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SniperPower>(),
        HoverTipFactory.FromPower<TrackPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        if (ownerCreature != null &&
            Owner?.Character is Character.Ruby ruby)
        {
            Stopwatch stopwatch =
                Stopwatch.StartNew();

            AudioHelper.PlayRandomGun();

            // =====================================================
            // 0.000 - GUN PREPARE
            // =====================================================

            ruby.PlayAnimation(
                ownerCreature,
                "gun_prepare");

            int hitIndex = 0;

            Creature? currentTarget = null;

            // =====================================================
            // FOUR-HIT ATTACK
            // =====================================================

            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(
                    DynamicVars.HitCount.IntValue)
                .FromCard(this, play)
                .Targeting(play.Target)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0f, 0f)
                .WithHitVfxNode(target =>
                {
                    currentTarget = target;
                    hitIndex++;

                    return null;
                })
                .BeforeDamage(async () =>
                {
                    if (currentTarget == null)
                        return;

                    // =================================================
                    // GUNSHOT TIMING
                    // =================================================

                    int shotOffset =
                        (hitIndex - 1) * 400;

                    // Gunshot SFX occurs 67 ms before gun_shoot.
                    int gunSfxTime =
                        200 + shotOffset;

                    int shootTime =
                        267 + shotOffset;

                    // =================================================
                    // GUNSHOT SFX
                    // =================================================

                    await WaitUntil(
                        stopwatch,
                        gunSfxTime);

                    SfxCmd.Play(
                        "res://Ruby/sfx/gun_2.wav",
                        0.7f);

                    // =================================================
                    // GUN SHOOT ANIMATION
                    // =================================================

                    await WaitUntil(
                        stopwatch,
                        shootTime);

                    var creatureNode =
                        NCombatRoom.Instance?
                            .GetCreatureNode(ownerCreature);

                    var animPlayer =
                        creatureNode?.Visuals?
                            .GetNodeOrNull<AnimationPlayer>(
                                "AnimationPlayer");

                    if (animPlayer != null)
                    {
                        animPlayer.Stop();
                    }

                    ruby.PlayAnimation(
                        ownerCreature,
                        "gun_shoot");

                    // =================================================
                    // PROJECTILE
                    // =================================================

                    await ruby.PlayProjectile(
                        ownerCreature,
                        currentTarget,
                        "gun_projectile",
                        new Vector2(150, 0),
                        150,
                        0.1f);

                    // =================================================
                    // IMPACT SFX + VFX
                    // =================================================

                    SfxCmd.Play(
                        "res://Ruby/sfx/gun_1.wav",
                        0.7f);

                    SfxCmd.Play(
                        "res://Ruby/sfx/from_killia/fire_impact (2).wav");

                    ruby.PlayVfxOnTarget(
                        currentTarget,
                        "res://Ruby/scenes/vfx.tscn",
                        "gun_hit");
                })
                .Execute(choiceContext);

            stopwatch.Stop();

            // =====================================================
            // ANIMATION END
            // =====================================================

            await Task.Delay(100);

            ruby.PlayAnimation(
                ownerCreature,
                "gun_end");

            await Task.Delay(333);
        }
        else
        {
            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(
                    DynamicVars.HitCount.IntValue)
                .FromCard(this, play)
                .Targeting(play.Target)
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/from_killia/fire_impact (2).wav")
                .Execute(choiceContext);
        }

        // =========================================================
        // APPLY TRACK
        // =========================================================

        if (play.Target != null &&
            !play.Target.IsDead &&
            !play.Target.HasPower<TrackPower>())
        {
            await PowerCmd.Apply<TrackPower>(
                choiceContext,
                play.Target,
                1,
                Owner.Creature,
                this,
                false);
        }
    }

    // =============================================================
    // TIMING HELPER
    // =============================================================

    private static async Task WaitUntil(
        Stopwatch stopwatch,
        int targetMilliseconds)
    {
        long remaining =
            targetMilliseconds -
            stopwatch.ElapsedMilliseconds;

        if (remaining > 0)
        {
            await Task.Delay(
                (int)remaining);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}