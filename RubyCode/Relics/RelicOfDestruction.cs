using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Ruby.RubyCode.Relics;

public class RelicOfDestruction : RubyRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    private bool _playedEnhancedHunter;
    private bool _playedEnhancedSniper;
    private bool _triggeredThisTurn;

    // =========================================================================
    // COUNTER
    // =========================================================================

    public override bool ShowCounter => true;

    public override int DisplayAmount =>
        (_playedEnhancedHunter ? 1 : 0) +
        (_playedEnhancedSniper ? 1 : 0);

    // =========================================================================
    // TURN RESET
    // =========================================================================

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != Owner.Creature.Side ||
            !participants.Contains(Owner.Creature))
        {
            return Task.CompletedTask;
        }

        _playedEnhancedHunter = false;
        _playedEnhancedSniper = false;
        _triggeredThisTurn = false;

        InvokeDisplayAmountChanged();

        return Task.CompletedTask;
    }

    // =========================================================================
    // ENHANCED ATTACK TRIGGER
    // =========================================================================

    public async Task OnEnhancedAttackPlayed(
        PlayerChoiceContext choiceContext,
        bool isHunter,
        bool isSniper)
    {
        if (_triggeredThisTurn)
            return;

        if (isHunter)
            _playedEnhancedHunter = true;

        if (isSniper)
            _playedEnhancedSniper = true;

        InvokeDisplayAmountChanged();

        if (!_playedEnhancedHunter ||
            !_playedEnhancedSniper)
        {
            return;
        }

        _triggeredThisTurn = true;

        Flash();

        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            1,
            Owner.Creature,
            null);
    }
}