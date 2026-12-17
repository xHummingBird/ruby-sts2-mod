using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Relics;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Relics;

public class HuntressLicense : RubyRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<TrackPower>()
    ];

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != Owner.Creature.Side)
            return;

        if (combatState.RoundNumber != 1)
            return;

        if (combatState.HittableEnemies.Count == 0)
            return;

        var rng = Owner.RunState.Rng.CombatTargets;

        var target = rng.NextItem(
            combatState.HittableEnemies);

        if (target == null)
            return;

        Flash();

        await PowerCmd.Apply<TrackPower>(
            new ThrowingPlayerChoiceContext(),
            target,
            1m,
            Owner.Creature,
            null);
    }
}