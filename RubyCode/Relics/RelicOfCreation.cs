using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Relics;

public class RelicOfCreation : RubyRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != Owner.Creature.Side ||
            !participants.Contains(Owner.Creature) ||
            Owner.PlayerCombatState.TurnNumber != 1)
        {
            return;
        }

        IReadOnlyList<CardModel> hunterCards =
            Owner.Character.CardPool
                .GetUnlockedCards(
                    Owner.UnlockState,
                    Owner.RunState.CardMultiplayerConstraint)
                .Where(card => card is IHunterCard)
                .ToList();

        if (hunterCards.Count == 0)
            return;

        CardModel? hunterCard =
            CardFactory.GetDistinctForCombat(
                    Owner,
                    hunterCards,
                    1,
                    Owner.RunState.Rng.CombatCardGeneration)
                .FirstOrDefault();

        if (hunterCard == null)
            return;

        hunterCard.SetToFreeThisTurn();

        Flash();

        await CardPileCmd.AddGeneratedCardToCombat(
            hunterCard,
            PileType.Hand,
            Owner);
    }
}
