using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Commands.Builders;

namespace Ruby.RubyCode.Relics;

public abstract class RubyRelicBase : RubyRelic
{
    [SavedProperty]
    public int StoredMastery { get; internal set; }
    
    protected int MasteryPerAttack = 3;
    protected int MasteryPerCrit = 3;

    private const decimal CriticalDamageMultiplier = 1.5m;
    private const int BaseCritChance = 10;
    private const int CritChancePerStack = 10;
    public virtual int MaxMastery => 100;

    private bool _CritActivated;
    private int _CritStacks;


    public override Task BeforeCombatStart()
    {
        //battle theme
        CrescentMasteryManager.Reset(Owner);
        return Task.CompletedTask;
    }

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        //battle theme victory
        Creature? creature = Owner?.Creature;
        if (Owner != null)
        {
            CrescentMasteryManager.Reset(Owner);
        }
        return;
    }

	public override async Task BeforeAttack(AttackCommand command)
	{

        if (command.Attacker == Owner.Creature)
        {
            Rng rng = Owner.RunState.Rng.CombatTargets;
            bool activated = rng.NextInt(1, 101) <= BaseCritChance + CritChancePerStack * _CritStacks;
            if (activated)
            {
                _CritActivated = true;
                _CritStacks = 0;
            }
            else
            {
                _CritStacks++;
            }
        }
        
	}

	public override Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
	{
        if (command.Attacker == Owner.Creature)
            _CritActivated = false;

        return Task.CompletedTask;
	}

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {

        if (dealer != Owner.Creature)
            return 1m;

        if (!props.IsPoweredAttack())
            return 1m;
        
        if (_CritActivated)
            return CriticalDamageMultiplier;

        return 1m;
    }

    internal void SetMastery(int value)
    {
        value = Math.Clamp(value, 0, MaxMastery);

        if (StoredMastery == value)
            return;

        StoredMastery = value;
        InvokeDisplayAmountChanged();
    }

}
