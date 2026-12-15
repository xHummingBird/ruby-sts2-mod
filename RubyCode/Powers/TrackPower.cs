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

    public override async Task AfterAttack(
        PlayerChoiceContext choiceContext,
        AttackCommand command)
    {
        if (command.Attacker == null ||
            command.TargetSide != Owner.Side ||
            command.Attacker.Side == Owner.Side)
            return;

        CardModel? card = command.CardPlay?.Card;

        bool targetsAll =
            card?.TargetType == TargetType.AllEnemies;

        if (!targetsAll && command.CardPlay?.Target != Owner)
            return;

        var attacker = command.Attacker;

        int finalThreshold =
            TrackThreshold +
            attacker.GetPowerAmount<CrescendoPower>() +
            (attacker.Player?.GetRelic<RedCrescent>() != null ? 1 : 0) +
            (attacker.GetPowerAmount<CrescentMasteryPower>() >= 3 ? 1 : 0);

        if (Amount < finalThreshold)
        {
            await PowerCmd.ModifyAmount(
                choiceContext,
                this,
                1,
                attacker,
                card);

            return;
        }

        if (card is not ISniperCard &&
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
        if (Owner == null || target == null || target != Owner)
            return 1m;

        if (dealer == null || !props.IsPoweredAttack())
            return 1m;

        var finalThreshold =
            TrackThreshold +
            dealer.GetPowerAmount<CrescendoPower>() +
            (dealer.Player?.GetRelic<RedCrescent>() != null ? 1 : 0);

        decimal trackBonus =
            0.1m * Math.Min(Amount, finalThreshold);

        // Killer Instinct doubles Track's damage bonus.
        if (dealer.HasPower<KillerInstinctPower>())
        {
            trackBonus *= 2m;
        }

        // Enhanced Buzzsaw Blast doubles it again.
        if (cardSource is BuzzsawBlast buzzsaw &&
            RubyEnhancementManager.IsEnhanced(buzzsaw))
        {
            trackBonus *= 2m;
        }

        return 1m + trackBonus;
    }
}
