using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Cards.Rare;

public class CorkscrewSlice() : RubyCard(
    2,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy), IHunterCard
{
    protected override bool ShouldGlowGoldInternal =>
        RubyEnhancementManager.IsEnhanced(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(21m, ValueProp.Move),
        new EnergyVar(1)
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

        var crescentRose =
            Owner.GetRelic<CrescentRose>();

        int criticalHitsBefore =
            crescentRose?.CriticalHitsThisCombat ?? 0;

        CenterCardCinematic.Start(
            RunManager.Instance.NetService.NetId);

        if (ownerCreature != null &&
            Owner?.Character is Character.Ruby ruby)
        {
            // =====================================================
            // 0.000 - VOICE + DASH SFX + ANIMATION
            // =====================================================

            AudioHelper.PlayCustom("corkscrew_slice.wav");

            SfxCmd.Play(
                "res://Ruby/sfx/dash.wav",
                0.7f);

            ruby.PlayAnimation(
                ownerCreature,
                "slice");

            // =====================================================
            // 0.150 - RUBY INVISIBLE / DASH
            // =====================================================

            await Task.Delay(150);

            await ruby.DashTo(
                ownerCreature,
                play.Target!,
                distance: -400f,
                durationSeconds: 0.05f,
                overrideAnim: "slice");

            // =====================================================
            // 0.200 - FINISHING SFX
            // =====================================================

            SfxCmd.Play(
                "res://Ruby/sfx/red_reaper_hit.wav",
                0.8f);

            // =====================================================
            // 0.250 - REAL HIT
            // =====================================================

            await Task.Delay(50);

            ruby.PlayVfxOnTarget(
                play.Target!,
                "res://Ruby/scenes/vfx.tscn",
                "scythe_hit");

            await CommonActions.CardAttack(this, play)
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/scythe_hit.wav")
                .Execute(choiceContext);

            // =====================================================
            // WAIT FOR ANIMATION BEFORE RETREAT
            // =====================================================

            await Task.Delay(200);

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

        // =========================================================
        // ENHANCED: CRITICAL ENERGY REFUND
        // =========================================================

        if (enhanced &&
            crescentRose != null &&
            crescentRose.CriticalHitsThisCombat >
                criticalHitsBefore)
        {
            await PlayerCmd.GainEnergy(
                DynamicVars.Energy.IntValue,
                Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1);
    }
}