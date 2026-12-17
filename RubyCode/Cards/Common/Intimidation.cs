using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;
using MegaCrit.Sts2.Core.Models.Powers;


namespace Ruby.RubyCode.Cards.Common;

public class Intimidation() : RubyCard(
    0,
    CardType.Skill,
    CardRarity.Common,
    TargetType.AllEnemies
)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        int currentLevel =
            Owner.Creature.GetPowerAmount<CrescentMasteryPower>();

        if (currentLevel <= 0)
            return;

        foreach (Creature enemy in CombatState.HittableEnemies)
        {
            await PowerCmd.Apply<IntimidationPower>(
                choiceContext,
                enemy,
                currentLevel,
                Owner.Creature,
                this);
        }
    }
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
