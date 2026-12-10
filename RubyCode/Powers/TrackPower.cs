using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Cards.Rare;

namespace Ruby.RubyCode.Powers;

public sealed class TrackPower : RubyPower
{
    private const int TrackThreshold = 3;

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.TargetSide != Owner.Side || command.Attacker?.Side == Owner.Side)
            return;

        var finalThreshold = TrackThreshold + Owner.GetPowerAmount<CrescendoPower>() + (Owner.Player.GetRelic<RedCrescent>() != null ? 1 : 0);;

        if (Amount < finalThreshold)
        {
            await PowerCmd.ModifyAmount(choiceContext, this, 1, command.Attacker, command.CardPlay?.Card);
            return;
        }

        if (Amount >= finalThreshold &&
            !(command.CardPlay?.Card is ISniperCard) &&
            !Owner.HasPower<RedRidingHoodPower>())
        {
            await PowerCmd.Remove(this);
        }
    }

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target != Owner)
            return 1m;

        if (!props.IsPoweredAttack())
            return 1m;

        var finalThreshold =
            TrackThreshold +
            Owner.GetPowerAmount<CrescendoPower>() + (Owner.Player.GetRelic<RedCrescent>() != null ? 1 : 0);;

        // Killer Instinct doubles Track's damage bonus.
        decimal trackBonus =
            0.1m * Math.Min(Amount, finalThreshold);

        if (dealer?.HasPower<KillerInstinctPower>() == true)
        {
            trackBonus *= 2m;
        }

        if (cardSource is BuzzsawBlast buzzsaw &&
            RubyEnhancementManager.IsEnhanced(buzzsaw))
        {
            trackBonus *= 2m;
        }

        return 1m + trackBonus;
    }
}
