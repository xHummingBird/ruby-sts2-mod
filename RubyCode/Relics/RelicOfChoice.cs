using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Ruby.RubyCode.Relics;

public class RelicOfChoice : RubyRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) ||
            Owner.PlayerCombatState.TurnNumber > 1)
            return;

        var cards =
            CardFactory.GetDistinctForCombat(
                    Owner,
                    Owner.Character.CardPool.GetUnlockedCards(
                        Owner.UnlockState,
                        Owner.RunState.CardMultiplayerConstraint),
                    3,
                    Owner.RunState.Rng.CombatCardGeneration)
                .ToList();

        if (cards.Count == 0)
            return;

        CardModel? selectedCard =
            await CardSelectCmd.FromChooseACardScreen(
                choiceContext,
                cards,
                Owner,
                canSkip: true);

        if (selectedCard == null)
            return;

        CardCmd.ApplyKeyword(
            selectedCard,
            CardKeyword.Retain);

        Flash();

        await CardPileCmd.AddGeneratedCardToCombat(
            selectedCard,
            PileType.Hand,
            Owner);
    }
}