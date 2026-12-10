using System.Diagnostics;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Rare;

public class Guillotine() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy), IHunterCard
{
    protected override bool ShouldGlowGoldInternal =>
        RubyEnhancementManager.IsEnhanced(this) &&
        CombatState.HittableEnemies.Any(enemy =>
            enemy.CurrentHp * 2 < enemy.MaxHp);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new HitCountVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<HunterPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        bool enhanced =
            RubyEnhancementManager.IsEnhanced(this);

        bool extraHits =
            enhanced &&
            play.Target != null &&
            play.Target.CurrentHp * 2 < play.Target.MaxHp;

        int hitCount =
            DynamicVars.HitCount.IntValue +
            (extraHits ? 2 : 0);

        CenterCardCinematic.Start(
            RunManager.Instance.NetService.NetId);

        if (ownerCreature != null &&
            Owner?.Character is Character.Ruby ruby)
        {
            AudioHelper.PlayRandomPhrase();

            // =====================================================
            // NORMAL: SCYTHE B
            // ENHANCED + LOW HP: COMBO 2
            // =====================================================

            if (!extraHits)
            {
                await ruby.DashTo(
                    ownerCreature,
                    play.Target!,
                    distance: 250f,
                    durationSeconds: 0.2f,
                    overrideAnim: "attack_2");

                SfxCmd.Play(
                    "res://Ruby/sfx/scythe_swing.wav",
                    0.7f);

                await Task.Delay(50);

                ruby.PlayVfxOnTarget(
                    play.Target!,
                    "res://Ruby/scenes/vfx.tscn",
                    "scythe_hit");

                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .WithHitCount(1)
                    .FromCard(this, play)
                    .Targeting(play.Target)
                    .WithNoAttackerAnim()
                    .WithHitFx(
                        null,
                        "res://Ruby/sfx/scythe_hit.wav")
                    .Execute(choiceContext);
            }
            else
            {
                Stopwatch stopwatch =
                    Stopwatch.StartNew();

                await ruby.DashTo(
                    ownerCreature,
                    play.Target!,
                    distance: 250f,
                    durationSeconds: 0.2f,
                    overrideAnim: "combo_2");

                // 0.200 - First swing
                SfxCmd.Play(
                    "res://Ruby/sfx/scythe_swing.wav",
                    0.7f);

                int hitIndex = 0;
                Creature? currentTarget = null;

                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .WithHitCount(hitCount)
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

                        if (hitIndex == 1)
                        {
                            // 0.250 - First hit
                            await WaitUntil(
                                stopwatch, 250);
                        }
                        else if (hitIndex == 2)
                        {
                            // 0.550 - Second swing
                            await WaitUntil(
                                stopwatch, 550);

                            SfxCmd.Play(
                                "res://Ruby/sfx/scythe_swing.wav",
                                0.7f);

                            // 0.600 - Second hit
                            await WaitUntil(
                                stopwatch, 600);
                        }
                        else if (hitIndex == 3)
                        {
                            // 0.900 - Third swing
                            await WaitUntil(
                                stopwatch, 900);

                            SfxCmd.Play(
                                "res://Ruby/sfx/scythe_swing.wav",
                                0.7f);

                            // 0.950 - Third hit
                            await WaitUntil(
                                stopwatch, 950);
                        }

                        SfxCmd.Play(
                            "res://Ruby/sfx/scythe_hit.wav");

                        ruby.PlayVfxOnTarget(
                            currentTarget,
                            "res://Ruby/scenes/vfx.tscn",
                            "scythe_hit");
                    })
                    .Execute(choiceContext);

                stopwatch.Stop();
            }

            // Allow the animation to finish before retreating.
            await Task.Delay(100);

            await ruby.Retreat(
                ownerCreature,
                duration: 0.2f);
        }
        else
        {
            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(hitCount)
                .FromCard(this, play)
                .Targeting(play.Target)
                .Execute(choiceContext);
        }

        CenterCardCinematic.End(
            RunManager.Instance.NetService.NetId);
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