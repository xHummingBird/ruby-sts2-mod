using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Cards;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Powers;

public class MarksmanshipPower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner)
            return 0m;

        if (!props.IsPoweredAttack())
            return 0m;

        if (cardSource is not RubyCard rubyCard ||
            cardSource is not ISniperCard)
            return 0m;

        if (!RubyEnhancementManager.IsEnhanced(rubyCard))
            return 0m;

        return Amount;
    }
}