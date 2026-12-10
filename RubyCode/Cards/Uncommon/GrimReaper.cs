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

namespace Ruby.RubyCode.Cards.Uncommon;

public class GrimReaper() : RubyCard(
    2,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy), IHunterCard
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
        HoverTipFactory.FromPower<HunterPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        bool enhanced =
            RubyEnhancementManager.IsEnhanced(this);

        int hitCount =
            DynamicVars.HitCount.IntValue +
            (enhanced ? 1 : 0);

        CenterCardCinematic.Start(
            RunManager.Instance.NetService.NetId);

        if (ownerCreature != null &&
            Owner?.Character is Character.Ruby ruby)
        {
            Stopwatch stopwatch =
                Stopwatch.StartNew();

            AudioHelper.PlayRandomSlash();

            // =====================================================
            // 0.000 - DASH
            // =====================================================

            await ruby.DashTo(
                ownerCreature,
                play.Target!,
                distance: 250f,
                durationSeconds: 0.2f,
                overrideAnim: enhanced
                    ? "combo_2"
                    : "combo");

            // =====================================================
            // 0.200 - FIRST SWING
            // =====================================================

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing.wav",
                0.7f);

            int hitIndex = 0;

            Creature? currentTarget = null;

            // =====================================================
            // MULTI-HIT ATTACK
            // =====================================================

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

                    // =============================================
                    // FIRST HIT - 0.250
                    // =============================================

                    if (hitIndex == 1)
                    {
                        await WaitUntil(
                            stopwatch,
                            250);
                    }

                    // =============================================
                    // SECOND SWING - 0.550
                    // SECOND HIT - 0.600
                    // =============================================

                    else if (hitIndex == 2)
                    {
                        await WaitUntil(
                            stopwatch,
                            550);

                        SfxCmd.Play(
                            "res://Ruby/sfx/scythe_swing.wav",
                            0.7f);

                        await WaitUntil(
                            stopwatch,
                            600);
                    }

                    // =============================================
                    // THIRD SWING - 0.900
                    // THIRD HIT - 0.950
                    // ENHANCED ONLY
                    // =============================================

                    else if (hitIndex == 3)
                    {
                        await WaitUntil(
                            stopwatch,
                            900);

                        SfxCmd.Play(
                            "res://Ruby/sfx/scythe_swing.wav",
                            0.7f);

                        await WaitUntil(
                            stopwatch,
                            950);
                    }

                    // =============================================
                    // HIT SFX + VFX
                    // =============================================

                    SfxCmd.Play(
                        "res://Ruby/sfx/scythe_hit.wav");

                    ruby.PlayVfxOnTarget(
                        currentTarget,
                        "res://Ruby/scenes/vfx.tscn",
                        "scythe_hit");
                })
                .Execute(choiceContext);

            stopwatch.Stop();

            // =====================================================
            // WAIT BEFORE RETREAT
            // =====================================================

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

    // =============================================================
    // ANIMATION TIMING HELPER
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