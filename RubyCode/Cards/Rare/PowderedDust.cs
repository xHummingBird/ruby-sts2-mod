using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Cards.Rare;

public class PowderedDust() : RubyCard(
    1,
    CardType.Power,
    CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var crescentRose =
            Owner.GetRelic<CrescentRose>();

        int masteryLevel =
            crescentRose?.CrescentMasteryLevel ?? 0;

        int totalStrength =
            2 + masteryLevel;

        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            totalStrength,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}