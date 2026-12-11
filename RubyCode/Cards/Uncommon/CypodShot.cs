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

public class CypodShot() : RubyCard(
    0,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.RandomEnemy), ISniperCard
{
    protected override bool HasEnergyCostX => true;

    protected override bool ShouldGlowGoldInternal =>
        RubyEnhancementManager.IsEnhanced(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SniperPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        bool enhanced =
            RubyEnhancementManager.IsEnhanced(this);

        int hitCount =
            ResolveEnergyXValue() + (enhanced ? 1 : 0);

        if (hitCount <= 0)
            return;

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
            Creature? currentTarget = null;

            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(hitCount)
                .FromCard(this, play)
                .TargetingRandomOpponents(CombatState)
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

                    int shotOffset =
                        (hitIndex - 1) * 400;

                    int gunSfxTime =
                        200 + shotOffset;

                    int shootTime =
                        267 + shotOffset;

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
                    // FIRING ANIMATION
                    // =================================================

                    await WaitUntil(
                        stopwatch,
                        shootTime);

                    // Force gun_shoot to restart for every shot.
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
                    // IMPACT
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
                .TargetingRandomOpponents(CombatState)
                .Execute(choiceContext);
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
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}