using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Common;

public class HuntersEye() : RubyCard(
    0,
    CardType.Skill,
    CardRarity.Common,
    TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<TrackPower>()
    ];

    protected override async Task OnPlay(
    PlayerChoiceContext choiceContext,
    CardPlay cardPlay)
    {
        foreach (var enemy in CombatState.HittableEnemies)
        {
            if (enemy.HasPower<TrackPower>())
                continue;

            await PowerCmd.Apply<TrackPower>(
                choiceContext,
                enemy,
                1,
                Owner.Creature,
                this,
                false);
        }
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}