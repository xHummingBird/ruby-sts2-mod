using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Rare;

public class WindWalk() : RubyCard(
    1,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(7m, ValueProp.Move)
    ];

    private bool HasTrackedEnemy =>
        CombatState.HittableEnemies.Any(
            enemy => enemy.HasPower<TrackPower>());

    protected override bool ShouldGlowGoldInternal =>
        HasTrackedEnemy;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        bool hasTrackedEnemy = HasTrackedEnemy;

        await CommonActions.CardBlock(this, play);

        if (hasTrackedEnemy)
        {
            await CommonActions.CardBlock(this, play);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}