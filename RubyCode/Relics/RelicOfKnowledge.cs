using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Ruby.RubyCode.Relics;

public class RelicOfKnowledge : RubyRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) ||
            Owner.PlayerCombatState.TurnNumber > 1)
        {
            return Task.CompletedTask;
        }

        var crescentRose =
            Owner.GetRelic<CrescentRose>();

        if (crescentRose == null)
            return Task.CompletedTask;

        Flash();

        crescentRose.GainMastery(20);

        return Task.CompletedTask;
    }
}