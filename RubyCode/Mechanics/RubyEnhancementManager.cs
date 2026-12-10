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

        if (card is IHunterCard &&
            (creature.HasPower<HunterPower>() ||
             creature.HasPower<ChargedBlossomPower>()))
            return true;

        if (card is ISniperCard &&
            (creature.HasPower<SniperPower>() ||
             creature.HasPower<ChargedBlossomPower>()))
            return true;

        return false;
    }
}