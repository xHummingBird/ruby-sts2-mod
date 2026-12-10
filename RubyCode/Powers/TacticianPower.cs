using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Powers;

public class TactitianPower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player.Creature != Owner)
            return Task.CompletedTask;

        var crescentRose =
            Owner.Player.GetRelic<CrescentRose>();

        if (crescentRose != null)
        {
            crescentRose.GainMastery((int)Amount);
        }

        return Task.CompletedTask;
    }
}