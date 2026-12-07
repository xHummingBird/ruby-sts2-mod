using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Relics;

public class SunderedRose : RubyRelic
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

        IReadOnlyList<CardModel> sniperCards =
            Owner.Character.CardPool
                .GetUnlockedCards(
                    Owner.UnlockState,
                    Owner.RunState.CardMultiplayerConstraint)
                .Where(card => card is ISniperCard)
                .ToList();

        if (sniperCards.Count == 0)
            return;

        CardModel? sniperCard =
            CardFactory.GetDistinctForCombat(
                    Owner,
                    sniperCards,
                    1,
                    Owner.RunState.Rng.CombatCardGeneration)
                .FirstOrDefault();

        if (sniperCard == null)
            return;

        sniperCard.SetToFreeThisTurn();

        Flash();

        await CardPileCmd.AddGeneratedCardToCombat(
            sniperCard,
            PileType.Hand,
            Owner);
    }
}
