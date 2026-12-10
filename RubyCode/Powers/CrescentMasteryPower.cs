using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Cards.Common;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Powers;

public sealed class CrescentMasteryPower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (base.Owner != dealer)
            return 0m;

        if (!props.IsPoweredAttack())
            return 0m;

        decimal bonus = 0m;

        // Level 1: All Attack cards deal +1 damage.
        if (Amount >= 1 && cardSource?.Type == CardType.Attack)
            bonus += 1m;

        // Level 2: Enhanced Hunter/Sniper cards deal +2 damage.
        if (Amount >= 2 && cardSource != null)
        {
            bool hunterEnhanced =
                cardSource is IHunterCard &&
                (base.Owner.HasPower<HunterPower>() || Amount >= 5);

            bool sniperEnhanced =
                cardSource is ISniperCard &&
                (base.Owner.HasPower<SniperPower>() || Amount >= 5);

            if (hunterEnhanced || sniperEnhanced)
                bonus += 2m;
        }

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
