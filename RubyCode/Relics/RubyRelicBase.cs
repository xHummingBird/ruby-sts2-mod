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
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ruby.RubyCode.Cards.Ancient;
using Ruby.RubyCode.Cards.Basic;
using Ruby.RubyCode.Cards.Common;
using Ruby.RubyCode.Cards.Rare;
using Ruby.RubyCode.Cards.Uncommon;
using Ruby.RubyCode.Extensions;

namespace Ruby.RubyCode.Relics;

public abstract class RubyRelicBase : RubyRelic
{
    [SavedProperty]
    public int StoredMastery { get; internal set; }
    
    private readonly Dictionary<CardPlay, bool> _reapEnhancements = new();
    
    public event Action? MasteryChanged;
    public event Action? CriticalChanged;

    public event Func<PlayerChoiceContext, Task>? CriticalHit;
    public event Func<PlayerChoiceContext, Task>? EnhancedAttackPlayed;

    protected int MasteryPerAttack = 3;
    protected int MasteryPerCrit = 3;

    protected virtual int MasteryPerLevel => 20;

    public virtual int MaxMastery => 100;

    public int CrescentMasteryLevel =>
        Math.Clamp(
            StoredMastery / MasteryPerLevel,
            0,
            MaxMastery / MasteryPerLevel);

    public override bool ShowCounter =>
        CombatManager.Instance.IsInProgress;

    public override int DisplayAmount => StoredMastery;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("MasteryPerLevel", MasteryPerLevel),
        new DynamicVar("MaxMastery", MaxMastery),
        new DynamicVar("MasteryPerAttack", MasteryPerAttack),
        new DynamicVar("MasteryPerCrit", MasteryPerCrit)
    ];

    private const decimal CriticalDamageMultiplier = 1.25m;
    private const int BaseCritChance = 10;
    private const int CritChancePerStack = 10;

    private bool _CritActivated;
    private int _CritStacks;
    private int _BonusCritical;
    private decimal _BonusCriticalDamage;

    // =========================================================================
    // COMBAT STATISTICS
    // =========================================================================

    public int CriticalHitsThisTurn { get; private set; }
    public int CriticalHitsThisCombat { get; private set; }

    public int EnhancementsThisTurn { get; private set; }
    public int EnhancementsThisCombat { get; private set; }

    public bool HasCritThisTurn => CriticalHitsThisTurn > 0;
    public bool HasCritThisCombat => CriticalHitsThisCombat > 0;

    public bool HasEnhancedThisTurn => EnhancementsThisTurn > 0;
    public bool HasEnhancedThisCombat => EnhancementsThisCombat > 0;
    
    private void ReducePetalDanceCosts()
    {
        foreach (var card in
                 Owner.PlayerCombatState.AllCards.OfType<PetalDance>())
        {
            card.ReduceCost();
        }
    }
    
    private static async Task InvokeAsync(
        Func<PlayerChoiceContext, Task>? handlers,
        PlayerChoiceContext choiceContext)
    {
        if (handlers == null)
            return;

        foreach (Func<PlayerChoiceContext, Task> handler
            in handlers.GetInvocationList())
        {
            await handler(choiceContext);
        }
    }
    public int CurrentCritChance =>
        Math.Clamp(
            BaseCritChance +
            (Owner.GetRelic<RedCrescent>() != null ? 10 : 0) +
            Owner.Creature.GetPowerAmount<CriticalMasteryPower>() +
            CritChancePerStack * _CritStacks +
            _BonusCritical,
            0,
            100);
    

    public void AddCritical(int amount)
    {
        if (amount <= 0)
            return;

        _BonusCritical += amount;

        CriticalChanged?.Invoke();
    }

    public void AddCriticalStack(int amount)
    {
        if (amount <= 0)
            return;

        _CritStacks += amount;

        CriticalChanged?.Invoke();
    }

    public void AddCriticalDamage(decimal amount)
    {
        if (amount <= 0)
            return;

        _BonusCriticalDamage += amount;
    }

    public void ResetCritical()
    {
        _CritStacks = 0;

        CriticalChanged?.Invoke();
    }


    public override async Task BeforeCombatStart()
    {
        CrescentMasteryManager.Reset(Owner);

        SetMastery(0);

        _CritActivated = false;
        _CritStacks = 0;

        CriticalHitsThisTurn = 0;
        CriticalHitsThisCombat = 0;

        EnhancementsThisTurn = 0;
        EnhancementsThisCombat = 0;

        await SyncCrescentMasteryPower(null);
        
        Creature? creature = Owner?.Creature;
        var room = Owner.RunState.CurrentRoom;

        if (room == null || !room.RoomType.IsCombatRoom())
            return;
        
        if (!LocalContext.IsMe(creature))
            return;
        
        BattleTheme.Play(
            RunManager.Instance.NetService.NetId,
            Owner.RunState.CurrentActIndex + 1,
            room.RoomType);
    }

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        //battle theme victory
        Creature? creature = Owner?.Creature;
        if (Owner != null)
        {
            CrescentMasteryManager.Reset(Owner);
        }
        
        if (!LocalContext.IsMe(creature))
            return;
        
        
        bool isBoss =
            room.RoomType == RoomType.Boss;
        
        BattleTheme.PlayVictoryFanfare(
            RunManager.Instance.NetService.NetId,
            isBoss);
    }
    
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != Owner.Creature.Side)
            return;

        CriticalHitsThisTurn = 0;
        EnhancementsThisTurn = 0;

        if (!Owner.Creature.HasPower<HunterPower>())
        {
            await PowerCmd.Apply<HunterPower>(
                new ThrowingPlayerChoiceContext(),
                Owner.Creature,
                1,
                Owner.Creature,
                null,
                true);
        }

        await SyncCrescentMasteryPower(null);
    }


    public override Task BeforeAttack(
        AttackCommand command)
    {
        if (command.Attacker != Owner.Creature)
            return Task.CompletedTask;

        Rng rng =
            Owner.RunState.Rng.CombatTargets;

        int critChance =
            CurrentCritChance;

        if (command.CardPlay?.Card is RedReaper redReaper &&
            RubyEnhancementManager.IsEnhanced(redReaper))
        {
            critChance += 50;
        }
        
        critChance =
            Math.Clamp(critChance, 0, 100);

        bool guaranteedSubito =
            command.CardPlay?.Card is Subito subito &&
            RubyEnhancementManager.IsEnhanced(subito);

        _CritActivated =
            guaranteedSubito ||
            Owner.Creature.HasPower<CriticalPower>() ||
            Owner.Creature.HasPower<DuskfallPower>() ||
            rng.NextInt(1, 101) <= critChance;

        return Task.CompletedTask;
    }

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker != Owner.Creature)
            return;

        if (_CritActivated)
        {
            CriticalHitsThisTurn++;
            CriticalHitsThisCombat++;
            ReducePetalDanceCosts();
                
            bool preserveCritical =
                command.CardPlay?.Card is SlidingSlash slidingSlash &&
                RubyEnhancementManager.IsEnhanced(slidingSlash);

            if (!preserveCritical)
            {
                ResetCritical();
            }

            GainMastery(MasteryPerCrit);

            await SyncCrescentMasteryPower(choiceContext);

            // =============================================================
            // CRITICAL TRIGGERS
            // =============================================================

            var enhancedPhysique =
                Owner.Creature.GetPower<EnhancedPhysiquePower>();

            if (enhancedPhysique != null)
            {
                await enhancedPhysique.OnCriticalHit(
                    choiceContext);
            }

            var bullsEye =
                Owner.Creature.GetPower<BullsEyePower>();

            if (bullsEye != null)
            {
                await bullsEye.OnCriticalHit(
                    choiceContext);
            }
        }
        else
        {
            _CritStacks++;

            CriticalChanged?.Invoke();
        }

        var criticalPower =
            Owner.Creature.GetPower<CriticalPower>();

        if (criticalPower != null &&
            !Owner.Creature.HasPower<DuskfallPower>())
        {
            await PowerCmd.Decrement(criticalPower);
        }

        _CritActivated = false;
    }
    
    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (!_CritActivated)
            return Task.CompletedTask;

        if (dealer != Owner.Creature)
            return Task.CompletedTask;

        if (!props.IsPoweredAttack())
            return Task.CompletedTask;

        if (Owner.Character is not Character.Ruby ruby)
            return Task.CompletedTask;

        ruby.PlayVfxOnTarget(
            target,
            "res://Ruby/scenes/vfx.tscn",
            "critical_hit");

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
        var critMultiplier = CriticalDamageMultiplier + _BonusCriticalDamage;
        
        if (dealer != Owner.Creature)
            return 1m;

        if (!props.IsPoweredAttack())
            return 1m;
        
        if (cardSource is LunarEdge lunarEdge &&
            RubyEnhancementManager.IsEnhanced(lunarEdge))
        {
            critMultiplier += 0.25m;
        }

        if (cardSource is RedReaper)
            critMultiplier += 0.5m;
        
        if (dealer.GetPowerAmount<CrescentMasteryPower>() >= 4)
            critMultiplier += 0.25m;

        if (dealer.Player.GetRelic<PennysSword>() != null)
            critMultiplier += 0.25m;

        if (dealer.GetPowerAmount<RedDividePower>() > 0)
        {
            var bonusMultiplier = dealer.GetPowerAmount<RedDividePower>()/100m;
            critMultiplier += bonusMultiplier;
        }
    
        // if (cardSource is Subito && dealer.HasPower<HunterPower>())
        //     _CritActivated = true;

        if (_CritActivated)
            return critMultiplier;

        return 1m;
    }

    public void GainMastery(int amount)
    {
        if (amount <= 0)
            return;

        SetMastery(StoredMastery + amount);
    }

    public void LoseMastery(int amount)
    {
        if (amount <= 0)
            return;

        SetMastery(StoredMastery - amount);
    }

    internal void SetMastery(int value)
    {
        value = Math.Clamp(value, 0, MaxMastery);

        if (StoredMastery == value)
            return;

        StoredMastery = value;

        InvokeDisplayAmountChanged();
        
        MasteryChanged?.Invoke();
    }

    private async Task SyncCrescentMasteryPower(
        PlayerChoiceContext? choiceContext)
    {
        Creature creature = Owner.Creature;

        int currentLevel =
            creature.GetPowerAmount<CrescentMasteryPower>();

        int targetLevel = CrescentMasteryLevel;

        if (targetLevel > currentLevel)
        {
            await PowerCmd.Apply<CrescentMasteryPower>(
                choiceContext ?? new ThrowingPlayerChoiceContext(),
                creature,
                targetLevel - currentLevel,
                creature,
                null);
        }
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
            return Task.CompletedTask;

        if (cardPlay.Card is not Reap reap)
            return Task.CompletedTask;

        _reapEnhancements[cardPlay] =
            RubyEnhancementManager.IsEnhanced(reap);

        return Task.CompletedTask;
    }
    
    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        CardModel card = cardPlay.Card;

        if (card.Owner != Owner)
            return;

        if (card.Type != CardType.Attack)
        {
            await SyncCrescentMasteryPower(choiceContext);
            return;
        }

        bool isHunterCard = card is IHunterCard;
        bool isSniperCard = card is ISniperCard;

        bool hasHunter =
            Owner.Creature.HasPower<HunterPower>();

        bool hasSniper =
            Owner.Creature.HasPower<SniperPower>();

        bool hasChargedBlossom =
            Owner.Creature.HasPower<ChargedBlossomPower>();

        bool hunterEnhanced =
            card is Reap
                ? _reapEnhancements.TryGetValue(
                    cardPlay, out bool reapEnhanced) && reapEnhanced
                : isHunterCard &&
                  (hasHunter || hasChargedBlossom);


        bool sniperEnhanced =
            isSniperCard &&
            (hasSniper || hasChargedBlossom);

        bool wasEnhanced =
            hunterEnhanced || sniperEnhanced;

        int masteryGain = 0;

        // Playing Hunter/Sniper cards.
        if (isHunterCard)
            masteryGain += MasteryPerAttack;

        if (isSniperCard)
            masteryGain += MasteryPerAttack;

        // Activating matching enhancements.
        if (isHunterCard && hunterEnhanced)
            masteryGain += MasteryPerAttack;

        if (isSniperCard && sniperEnhanced)
        {  
            var bonusMastery = Owner.Creature.GetPowerAmount<HyperballisticPower>();
            masteryGain += MasteryPerAttack;
            masteryGain += bonusMastery;
        }

        if (wasEnhanced)
        {
            EnhancementsThisTurn++;
            EnhancementsThisCombat++;
            ReducePetalDanceCosts();

            // =============================================================
            // TEAM PLAYER
            // =============================================================

            var teamPlayer =
                Owner.Creature.GetPower<TeamPlayerPower>();

            if (teamPlayer != null)
            {
                await teamPlayer.OnEnhancedAttackPlayed(
                    choiceContext);
            }

            // =============================================================
            // DUST TO DUST
            // =============================================================

            var dustToDust =
                Owner.Creature.GetPower<DustToDustPower>();

            if (dustToDust != null)
            {
                await dustToDust.OnEnhancedAttackPlayed(
                    choiceContext);
            }

            // =============================================================
            // RELIC OF DESTRUCTION
            // =============================================================

            var relicOfDestruction =
                Owner.GetRelic<RelicOfDestruction>();

            if (relicOfDestruction != null)
            {
                await relicOfDestruction.OnEnhancedAttackPlayed(
                    choiceContext,
                    isHunterCard,
                    isSniperCard);
            }
            
            if (hunterEnhanced)
            {
                var extrasensory =
                    Owner.Creature.GetPower<ExtrasensoryPerceptionPower>();

                if (extrasensory != null)
                {
                    await extrasensory.OnEnhancedHunterPlayed(
                        choiceContext);
                }
            }
        }


        if (masteryGain > 0)
        {
            GainMastery(masteryGain);
        }
        
        await SyncCrescentMasteryPower(choiceContext);
        // Every Attack consumes both enhancements.
        if (card is not Reap)
        {
            if (hasHunter)
            {
                var hunter = Owner.Creature.GetPower<HunterPower>();

                if (hunter != null)
                    await PowerCmd.Remove(hunter);
            }

            if (hasSniper)
            {
                var sniper = Owner.Creature.GetPower<SniperPower>();

                if (sniper != null)
                    await PowerCmd.Remove(sniper);
            }

            else if (!hasSniper && isSniperCard)
                await PowerCmd.Apply<SniperPower>(choiceContext, Owner.Creature, 1, Owner.Creature, cardPlay.Card,
                    true);
        }
        _reapEnhancements.Remove(cardPlay);
    }
}
