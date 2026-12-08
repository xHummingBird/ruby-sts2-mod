using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Ruby.RubyCode.Powers;

public class DustToDustPower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task OnEnhancedAttackPlayed(
        PlayerChoiceContext choiceContext)
    {
        if (CombatState.HittableEnemies.Count == 0)
            return;

        Flash();

        await CreatureCmd.Damage(
            choiceContext,
            CombatState.HittableEnemies,
            Amount,
            ValueProp.Unpowered,
            Owner);
    }
}