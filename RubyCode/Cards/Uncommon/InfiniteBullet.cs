using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Ruby.RubyCode.Cards.Uncommon;

public class InfiniteBullet() : RubyCard(
    1,
    CardType.Skill,
    CardRarity.Uncommon,
    TargetType.Self)
{
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        CardModel? drawnCard;

        do
        {
            drawnCard = await CardPileCmd.Draw(
                choiceContext,
                Owner);
        }
        while (
            drawnCard != null &&
            drawnCard.Type == CardType.Attack &&
            CardPile.GetCards(Owner, PileType.Hand).Count()
            < CardPile.MaxCardsInHand);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}