using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Cards.Common;

public class AuraRegeneration() : RubyCard(
    1,
    CardType.Skill,
    CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Mastery", 6),
        new CardsVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var crescentRose =
            Owner.GetRelic<CrescentRose>();

        if (crescentRose != null)
        {
            crescentRose.GainMastery(
                DynamicVars["Mastery"].IntValue);
        }

        await CardPileCmd.Draw(
            choiceContext,
            DynamicVars.Cards.IntValue,
            Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Mastery"].UpgradeValueBy(2m);
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}