using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Ruby.RubyCode.Powers;

public class BullsEyePower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public async Task OnCriticalHit(
        PlayerChoiceContext choiceContext)
    {
        Flash();

        await PlayerCmd.GainEnergy(Amount, Owner.Player);
    }
}