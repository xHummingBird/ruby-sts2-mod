using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Powers;

public class HyperballisticPower : RubyPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    // protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    // [
    //     HoverTipFactory.FromKeyword(CardKeyword.Retain)
    // ];
    //
    // // =========================================================================
    // // DYNAMIC RETAIN
    // // =========================================================================
    //
    // public override bool TryModifyKeywordsInCombat(
    //     CardModel card,
    //     ISet<CardKeyword> keywords)
    // {
    //     if (card.Owner != Owner.Player)
    //         return false;
    //
    //     if (card is not ISniperCard)
    //         return false;
    //
    //     return keywords.Add(CardKeyword.Retain);
    // }
    //
    // // =========================================================================
    // // POWER APPLIED
    // // =========================================================================
    //
    // public override Task AfterApplied(
    //     Creature? applier,
    //     CardModel? cardSource)
    // {
    //     InvokeKeywordsChangedOnSniperCards(
    //         Owner.Player);
    //
    //     return Task.CompletedTask;
    // }
    //
    // // =========================================================================
    // // POWER REMOVED
    // // =========================================================================
    //
    // public override Task AfterRemoved(
    //     Creature oldOwner)
    // {
    //     InvokeKeywordsChangedOnSniperCards(
    //         oldOwner.Player);
    //
    //     return Task.CompletedTask;
    // }
    //
    // // =========================================================================
    // // REFRESH SNIPER KEYWORDS
    // // =========================================================================
    //
    // private static void InvokeKeywordsChangedOnSniperCards(
    //     MegaCrit.Sts2.Core.Entities.Players.Player player)
    // {
    //     foreach (CardModel card in
    //         player.PlayerCombatState.AllCards.Where(
    //             card => card is ISniperCard))
    //     {
    //         card.InvokeKeywordsChanged();
    //     }
    // }
}