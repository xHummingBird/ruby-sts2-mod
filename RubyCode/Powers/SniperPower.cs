using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Ruby.RubyCode.Powers;


public class SniperPower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Amount < 1 || cardPlay.Card.Owner != Owner.Player)
            return;

        if (cardPlay.Card is ISniperCard sniperCard)
        {
            if (!sniperCard.EnhancedOnPlay)
                return;

            await sniperCard.OnEnhancedPlay(choiceContext, cardPlay);
            await PowerCmd.Remove(this);
            return;
        }

        if (cardPlay.Card.Type != CardType.Attack)
            return;

        await PowerCmd.Remove(this);
    }
}
    