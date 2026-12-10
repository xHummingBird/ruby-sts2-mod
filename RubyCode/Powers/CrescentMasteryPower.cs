using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Cards;
using Ruby.RubyCode.Cards.Common;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Powers;

public sealed class CrescentMasteryPower : RubyPower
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
        if (Owner != dealer)
            return 0m;

        if (!props.IsPoweredAttack())
            return 0m;

        if (cardSource?.Type != CardType.Attack)
            return 0m;

        decimal bonus = 0m;

        bool enhanced =
            cardSource is RubyCard rubyCard &&
            RubyEnhancementManager.IsEnhanced(rubyCard);

        // Level 1: Enhanced Attacks deal +1 damage.
        if (Amount >= 1 && enhanced)
            bonus += 1m;

        // Level 2: All Attacks deal +1 damage.
        if (Amount >= 2)
            bonus += 1m;

        // Level 5: Enhanced Attacks deal +2 additional damage.
        if (Amount >= 5 && enhanced)
            bonus += 2m;

        return bonus;
    }
    
    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card.Owner?.Creature != Owner)
            return false;

        if (card is not RifleShot rifleShot)
            return false;

        if (!RubyEnhancementManager.IsEnhanced(rifleShot))
            return false;

        modifiedCost = 0m;
        return true;
    }
}