using System.Diagnostics;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Cards.Rare;

public class PetalBurst() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy)
{
    private int HunterAttacksThisCombat =>
        CombatManager.Instance.History.CardPlaysFinished.Count(
            entry =>
                entry.CardPlay.Card.Owner == Owner &&
                entry.CardPlay.Card is IHunterCard);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(10m),
        new ExtraDamageVar(2m),

        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((card, _) =>
                card is PetalBurst petalBurst
                    ? petalBurst.HunterAttacksThisCombat
                    : 0m)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        CenterCardCinematic.Start(
            RunManager.Instance.NetService.NetId);

        if (ownerCreature != null &&
            Owner?.Character is Character.Ruby ruby)
        {
            Stopwatch stopwatch =
                Stopwatch.StartNew();

            // =====================================================
            // 0.000 - VOICE + SFX + ANIMATION
            // =====================================================

            AudioHelper.PlayCustom("special1 (2).wav");

            SfxCmd.Play(
                "res://Ruby/sfx/dash.wav",
                0.7f);

            SfxCmd.Play(
                "res://Ruby/sfx/dash_petal_burst.wav",
                0.7f);

            ruby.PlayAnimation(
                ownerCreature,
                "petal_burst");

            // =====================================================
            // 0.400 - DASH
            // =====================================================

            await WaitUntil(stopwatch, 400);

            await ruby.DashTo(
                ownerCreature,
                play.Target!,
                distance: -350f,
                durationSeconds: 0.05f,
                overrideAnim: "petal_burst");

            // =====================================================
            // 0.450 - VFX + FIRST FAKE HIT
            // =====================================================

            ruby.PlayVfxOnTarget(
                play.Target!,
                "res://Ruby/scenes/vfx.tscn",
                "petal_burst_hit");

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                playHitVfx: false);

            // =====================================================
            // 0.550 - SECOND FAKE HIT
            // =====================================================

            await WaitUntil(stopwatch, 550);

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                playHitVfx: false);

            // =====================================================
            // 0.650 - THIRD FAKE HIT
            // =====================================================

            await WaitUntil(stopwatch, 650);

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                playHitVfx: false);

            // =====================================================
            // 0.750 - FOURTH FAKE HIT
            // =====================================================

            await WaitUntil(stopwatch, 750);

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                playHitVfx: false);

            // =====================================================
            // 0.850 - FIFTH FAKE HIT
            // =====================================================

            await WaitUntil(stopwatch, 850);

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                playHitVfx: false);

            // =====================================================
            // 0.950 - REAL HIT
            // =====================================================

            await WaitUntil(stopwatch, 950);

            await CommonActions.CardAttack(this, play)
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/scythe_hit.wav")
                .Execute(choiceContext);

            stopwatch.Stop();

            // =====================================================
            // RETREAT IMMEDIATELY
            // =====================================================

            await ruby.Retreat(
                ownerCreature,
                duration: 0.2f);
        }
        else
        {
            await CommonActions.CardAttack(this, play)
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/slash_1.wav")
                .Execute(choiceContext);
        }

        CenterCardCinematic.End(
            RunManager.Instance.NetService.NetId);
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
            await Task.Delay((int)remaining);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}