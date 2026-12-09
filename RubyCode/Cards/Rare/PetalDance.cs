using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Cards.Rare;

public class PetalDance() : RubyCard(
    9,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(30m, ValueProp.Move)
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
            // =========================================================
            // 0.000 - VOICE + DASH
            // =========================================================

            AudioHelper.PlayCustom("petal_dance.wav");

            await ruby.DashTo(
                ownerCreature,
                play.Target!,
                durationSeconds: 0.2f,
                distance: 350f,
                overrideAnim: "petal_dance");

            // =========================================================
            // 0.200 - FIRST SWING
            // =========================================================

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing_2.wav",
                0.7f);

            await Task.Delay(100);

            // 0.300 - FIRST FAKE HIT

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                hitVfx: "scythe_hit");

            await Task.Delay(100);

            // =========================================================
            // 0.400 - SECOND SWING
            // =========================================================

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing_2.wav",
                0.7f);

            await Task.Delay(100);

            // 0.500 - SECOND FAKE HIT

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                hitVfx: "scythe_hit");

            await Task.Delay(150);

            // =========================================================
            // 0.650 - THIRD SWING
            // =========================================================

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing_2.wav",
                0.7f);

            await Task.Delay(100);

            // 0.750 - THIRD FAKE HIT

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                hitVfx: "scythe_hit");

            await Task.Delay(50);

            // =========================================================
            // 0.800 - FOURTH SWING
            // =========================================================

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing_2.wav",
                0.7f);

            await Task.Delay(100);

            // 0.900 - FOURTH FAKE HIT

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                hitVfx: "scythe_hit");

            await Task.Delay(100);

            // =========================================================
            // 1.000 - FIFTH SWING
            // =========================================================

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing_2.wav",
                0.7f);

            await Task.Delay(100);

            // 1.100 - FIFTH FAKE HIT

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                hitVfx: "scythe_hit");

            await Task.Delay(50);

            // =========================================================
            // 1.150 - SIXTH SWING
            // =========================================================

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing_2.wav",
                0.7f);

            await Task.Delay(100);

            // 1.250 - SIXTH FAKE HIT

            RubyExtensions.CombatHelpers.RubyFakeHit(
                ownerCreature,
                play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav",
                hitVfx: "scythe_hit");

            await Task.Delay(300);

            // =========================================================
            // 1.550 - FINISHING VOICE
            // =========================================================

            AudioHelper.PlayCustom("special2 (2).wav");

            await Task.Delay(350);

            // =========================================================
            // 1.900 - FINISHING SFX
            // =========================================================

            SfxCmd.Play(
                "res://Ruby/sfx/red_reaper_hit.wav",
                0.8f);

            await Task.Delay(33);

            // =========================================================
            // 1.933 - REAL HIT
            // =========================================================

            ruby.PlayVfxOnTarget(
                play.Target!,
                "res://Ruby/scenes/vfx.tscn",
                "scythe_hit");

            await CommonActions.CardAttack(this, play)
                .WithHitFx(null, "res://Ruby/sfx/scythe_hit.wav")
                .Execute(choiceContext);

            // =========================================================
            // RETREAT
            // =========================================================

            await Task.Delay(300);

            await ruby.Retreat(
                ownerCreature,
                duration: 0.2f);
        }
        else
        {
            await CommonActions.CardAttack(this, play)
                .WithHitFx(null, "res://Ruby/sfx/scythe_hit.wav")
                .Execute(choiceContext);
        }

        CenterCardCinematic.End(
            RunManager.Instance.NetService.NetId);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-2);
    }
    
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this || IsClone)
            return Task.CompletedTask;

        var relic = Owner.GetRelic<CrescentRose>();

        if (relic == null)
            return Task.CompletedTask;

        int reductions =
            relic.EnhancementsThisCombat +
            relic.CriticalHitsThisCombat;

        EnergyCost.AddThisCombat(-reductions);

        return Task.CompletedTask;
    }
    
    public void ReduceCost()
    {
        EnergyCost.AddThisCombat(-1);
    }
}