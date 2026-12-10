using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Cards.Uncommon;

public class BloodMoon() : RubyCard(
    1,
    CardType.Skill,
    CardRarity.Uncommon,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var eligibleCards =
            Owner.Character.CardPool.GetUnlockedCards(
                    Owner.UnlockState,
                    Owner.RunState.CardMultiplayerConstraint)
                .Where(card =>
                    card is IHunterCard ||
                    card is ISniperCard)
                .ToList();

        if (eligibleCards.Count == 0)
            return;

        CardModel generatedCard =
            CardFactory.GetDistinctForCombat(
                    Owner,
                    eligibleCards,
                    1,
                    Owner.RunState.Rng.CombatCardGeneration)
                .First();

        generatedCard.EnergyCost.SetThisTurn(0);

        await CardPileCmd.AddGeneratedCardsToCombat(
            [generatedCard],
            PileType.Hand,
            Owner);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}