using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Ruby.RubyCode.Powers;

public class ExtrasensoryPerceptionPower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public async Task OnEnhancedHunterPlayed(
        PlayerChoiceContext choiceContext)
    {
        Flash();

        await CardPileCmd.Draw(
            choiceContext,
            (int)Amount,
            Owner.Player);
    }
}