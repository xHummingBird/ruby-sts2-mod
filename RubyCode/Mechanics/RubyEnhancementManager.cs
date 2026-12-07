using MegaCrit.Sts2.Core.Entities.Cards;
using Ruby.RubyCode.Cards;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Mechanics;

public static class RubyEnhancementManager
{
    public static bool IsEnhanced(RubyCard card)
    {
        var creature = card.Owner?.Creature;

        if (creature == null)
            return false;

        // Crescent Mastery level 5 enhances both attack types.
        if (creature.GetPower<CrescentMasteryPower>() is { Amount: >= 5 })
            return card is IHunterCard || card is ISniperCard;

        // Hunter enhancement.
        if (card is IHunterCard && creature.HasPower<HunterPower>())
            return true;

        // Sniper enhancement.
        if (card is ISniperCard && creature.HasPower<SniperPower>())
            return true;

        return false;
    }
}
