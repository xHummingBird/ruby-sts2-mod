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

namespace Ruby.RubyCode.Cards.Ancient;

public class TriBlast() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Ancient,
    TargetType.AllEnemies), ISniperCard
{
    protected override bool ShouldGlowGoldInternal =>
        RubyEnhancementManager.IsEnhanced(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move),
        new HitCountVar(3),
        new PowerVar<KillerInstinctPower>(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SniperPower>(),
        HoverTipFactory.FromPower<TrackPower>(),
        HoverTipFactory.FromPower<KillerInstinctPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        bool enhanced =
            RubyEnhancementManager.IsEnhanced(this);

        int hitCount =
            DynamicVars.HitCount.IntValue;

        if (ownerCreature != null &&
            Owner?.Character is Character.Ruby ruby)
        {
            Stopwatch stopwatch =
                Stopwatch.StartNew();

            AudioHelper.PlayRandomGun();

            ruby.PlayAnimation(
                ownerCreature,
                "gun_prepare");

            int hitIndex = 0;

            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(hitCount)
                .FromCard(this, play)
                .TargetingAllOpponents(CombatState)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0f, 0f)
                .WithHitVfxNode(target =>
                {
                    hitIndex++;

                    return null;
                })
                .BeforeDamage(async () =>
                {
                    int shotOffset =
                        (hitIndex - 1) * 400;

                    int gunSfxTime =
                        200 + shotOffset;

                    int shootTime =
                        267 + shotOffset;

                    // =================================================
                    // ELEMENT SELECTION
                    // =================================================

                    string hitVfx;
                    string hitSfx;

                    switch (hitIndex)
                    {
                        case 1:
                            hitVfx = "electric_hit";
                            hitSfx = "charged_thunder (2).wav";
                            break;

                        case 2:
                            hitVfx = "ice_hit";
                            hitSfx = "ice.wav";
                            break;

                        default:
                            hitVfx = "fire_hit";
                            hitSfx = "fire_impact (2).wav";
                            break;
                    }

                    // =================================================
                    // GUNSHOT SOUND
                    // =================================================

                    await WaitUntil(
                        stopwatch,
                        gunSfxTime);

                    SfxCmd.Play(
                        "res://Ruby/sfx/gun_2.wav",
                        0.7f);

                    // =================================================
                    // GUN SHOOT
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
                    // PROJECTILES TO ALL ENEMIES
                    // =================================================

                    var targets =
                        CombatState.HittableEnemies.ToList();

                    var projectileTasks = targets
                        .Select(target =>
                            ruby.PlayProjectile(
                                ownerCreature,
                                target,
                                "gun_projectile",
                                new Vector2(150, 0),
                                150,
                                0.1f))
                        .ToArray();

                    await Task.WhenAll(projectileTasks);

                    // =================================================
                    // ELEMENTAL IMPACT
                    // =================================================

                    SfxCmd.Play(
                        "res://Ruby/sfx/gun_1.wav",
                        0.7f);

                    SfxCmd.Play(
                        $"res://Ruby/sfx/from_killia/{hitSfx}");

                    foreach (var target in targets)
                    {
                        ruby.PlayVfxOnTarget(
                            target,
                            "res://Ruby/scenes/vfx.tscn",
                            hitVfx);
                    }
                })
                .Execute(choiceContext);

            stopwatch.Stop();

            // =====================================================
            // END ANIMATION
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
                .WithHitCount(hitCount)
                .FromCard(this, play)
                .TargetingAllOpponents(CombatState)
                .Execute(choiceContext);
        }

        // =========================================================
        // APPLY TRACK
        // =========================================================

        foreach (var enemy in CombatState.HittableEnemies.ToList())
        {
            if (enemy.HasPower<TrackPower>())
                continue;

            await PowerCmd.Apply<TrackPower>(
                choiceContext,
                enemy,
                1,
                Owner.Creature,
                this,
                false);
        }

        // =========================================================
        // SNIPER ENHANCEMENT
        // =========================================================

        if (enhanced)
        {
            await PowerCmd.Apply<KillerInstinctPower>(
                choiceContext,
                Owner.Creature,
                DynamicVars["KillerInstinctPower"].BaseValue,
                Owner.Creature,
                this);
        }
    }

    private static async Task WaitUntil(
        Stopwatch stopwatch,
        int targetMilliseconds)
    {
        long remaining =
            targetMilliseconds -
            stopwatch.ElapsedMilliseconds;

        if (remaining > 0)
        {
            await Task.Delay((int)remaining);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["KillerInstinctPower"]
            .UpgradeValueBy(1m);
    }
}