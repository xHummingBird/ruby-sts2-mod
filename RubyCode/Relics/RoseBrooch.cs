using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Cards;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Relics;

public class RoseBrooch : RubyRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Shop;

    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner.Creature)
            return 0m;

        if (!props.IsPoweredAttack())
            return 0m;

        if (cardSource is not RubyCard rubyCard)
            return 0m;

        if (!RubyEnhancementManager.IsEnhanced(rubyCard))
            return 0m;

        return 2m;
    }
}