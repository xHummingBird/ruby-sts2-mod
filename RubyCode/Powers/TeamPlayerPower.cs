using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Ruby.RubyCode.Powers;

public class TeamPlayerPower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task OnEnhancedAttackPlayed(
        PlayerChoiceContext choiceContext)
    {
        Flash();

        await CreatureCmd.GainBlock(
            choiceContext,
            Owner,
            Amount,
            ValueProp.Unpowered);
    }
}