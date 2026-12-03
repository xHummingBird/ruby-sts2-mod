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

namespace Ruby.RubyCode.Relics;

public abstract class RubyRelicBase : RubyRelic
{
    [SavedProperty]
    public int StoredReiryoku { get; internal set; }

    protected virtual int ReiryokuPerTurn => 5;

    protected virtual int ReiryokuPerAttack => 3;

    protected virtual int ReiryokuPerGetsuga => 6;

    protected virtual int BankaiHosTurns => 2;

    protected virtual int HealPerCombatVictory => 5;

    public override bool ShowCounter => true;

    public override int DisplayAmount => StoredReiryoku;

    public override Task BeforeCombatStart()
    {
        ReiryokuManager.Reset(Owner);
        Creature? creature = Owner?.Creature;
        var room = Owner.RunState.CurrentRoom;

        if (room == null || !room.RoomType.IsCombatRoom())
            return Task.CompletedTask;
        
        if (!LocalContext.IsMe(creature))
            return Task.CompletedTask;
        
        BattleTheme.Play(
            RunManager.Instance.NetService.NetId,
            Owner.RunState.CurrentActIndex + 1,
            room.RoomType);

        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState
    )
    {
        if (side != Owner.Creature.Side)
            return;

        ReiryokuManager.GainReiryoku(Owner, ReiryokuPerTurn);

        await CheckBankaiReady(new BlockingPlayerChoiceContext(), null);
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay
    )
    {
        CardModel card = cardPlay.Card;

        if (card.Owner != Owner)
            return;

        // Getsuga Tenshou cards are attacks too, but only grant their own amount.
        int gain = card switch
        {
            IGetsugaCard => ReiryokuPerGetsuga,
            { Type: CardType.Attack } => ReiryokuPerAttack,
            _ => 0
        };

        if (card.Type is CardType.Attack || card is IGetsugaCard)
            gain += Owner.Creature.GetPowerAmount<ReiatsuControlPower>();

        ReiryokuManager.GainReiryoku(Owner, gain);

        await CheckBankaiReady(choiceContext, card);
    }
    
    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target != Owner.Creature ||
            result.UnblockedDamage <= 0 ||
            Owner.Creature.CombatState.CurrentSide != Owner.Creature.Side)
        {
            return;
        }

        ICombatState? combatState = Owner.Creature.CombatState;
        if (combatState is null)
            return;
    
        if (combatState.CurrentSide != Owner.Creature.Side)
            return;

        if (target.HasPower<TrueBankaiPower>() || target.HasPower<BankaiHosPower>())
            return;

        if (!target.HasPower<SpiritualBalancePower>())
            return;
        
        ReiryokuManager.GainReiryoku(Owner, target.GetPowerAmount<SpiritualBalancePower>());
        
        await CheckBankaiReady(choiceContext, cardSource);
    }
    

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        Creature? creature = Owner?.Creature;
        
        Flash();
        await CreatureCmd.Heal(base.Owner.Creature, HealPerCombatVictory);

        if (Owner != null)
            ReiryokuManager.Reset(Owner);
        
        if (!LocalContext.IsMe(creature))
            return;
        
        
        bool isBoss =
            room.RoomType == RoomType.Boss;
        
        BattleTheme.PlayVictoryFanfare(
            RunManager.Instance.NetService.NetId,
            isBoss);

        return;
    }

    internal void SetReiryoku(int value)
    {
        value = Math.Clamp(value, 0, MaxReiryoku);

        if (StoredReiryoku == value)
            return;

        StoredReiryoku = value;
        InvokeDisplayAmountChanged();
    }

    // public async Task CheckBankaiReady(PlayerChoiceContext choiceContext, CardModel? card)
    // {
    //     if (!ReiryokuManager.IsFull(Owner))
    //         return;

    //     // Bankai cannot be stacked.
    //     if (ReiryokuManager.IsInTrueBankai(Owner) || ReiryokuManager.IsInBankaiHos(Owner))
    //         return;


    //     ICombatState? combatState = Owner.Creature.CombatState;
    //     if (combatState is null)
    //         return;

    //     var options = new List<CardModel>
    //     {
    //         combatState.CreateCard<BankaiHos>(Owner),
    //         combatState.CreateCard<TrueBankai>(Owner)
    //     };

    //     CardModel? chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, Owner, canSkip: false);
    //     if (chosen is null)
    //         return;
        
    //     Flash();
    //     CardCmd.ApplyKeyword(chosen, CardKeyword.Exhaust);
    //     if (Owner.GetRelic<Hougyoku>() != null)
    //         CardCmd.Upgrade(chosen);
    //     await CardCmd.AutoPlay(choiceContext, chosen, null);

    // }
}
