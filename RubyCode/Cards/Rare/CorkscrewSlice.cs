using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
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
        bool enhanced =
            RubyEnhancementManager.IsEnhanced(this);

        var crescentRose =
            Owner.GetRelic<CrescentRose>();

        int criticalHitsBefore =
            crescentRose?.CriticalHitsThisCombat ?? 0;

        await CommonActions.CardAttack(this, play)
            .Execute(choiceContext);

        int criticalHitsAfter =
            crescentRose?.CriticalHitsThisCombat ?? 0;

        if (enhanced &&
            criticalHitsAfter > criticalHitsBefore)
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