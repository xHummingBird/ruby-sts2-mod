using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Powers;

public class HybridWeaponryPower : RubyPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Ethereal)
    ];

    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        if (player != Owner.Player)
            return;

        IReadOnlyList<CardModel> eligibleCards =
            Owner.Player.Character.CardPool
                .GetUnlockedCards(
                    player.UnlockState,
                    player.RunState.CardMultiplayerConstraint)
                .Where(card =>
                    card is IHunterCard ||
                    card is ISniperCard)
                .ToList();

        if (eligibleCards.Count == 0)
            return;

        CardModel[] generatedCards =
            new CardModel[(int)Amount];

        Rng rng =
            Owner.Player.RunState.Rng.CombatCardGeneration;

        for (int i = 0; i < generatedCards.Length; i++)
        {
            CardModel generatedCard =
                CardFactory.GetDistinctForCombat(
                    player,
                    eligibleCards,
                    1,
                    rng)
                .First();

            CardCmd.ApplyKeyword(
                generatedCard,
                CardKeyword.Ethereal);

            generatedCards[i] =
                generatedCard;
        }

        Flash();

        await CardPileCmd.AddGeneratedCardsToCombat(
            generatedCards,
            PileType.Hand,
            Owner.Player);
    }
}