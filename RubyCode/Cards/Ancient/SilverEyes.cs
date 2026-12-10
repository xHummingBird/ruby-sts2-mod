using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Ancient;

public class SilverEyes() : RubyCard(
    0,
    CardType.Skill,
    CardRarity.Ancient,
    TargetType.AnyEnemy)
{
    public override TargetType TargetType =>
        IsUpgraded
            ? TargetType.AllEnemies
            : TargetType.AnyEnemy;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        StunIntent.GetStaticHoverTip(),
        HoverTipFactory.FromPower<TrackPower>(),
        HoverTipFactory.FromPower<HunterPower>(),
        HoverTipFactory.FromPower<SniperPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var targets = IsUpgraded
            ? CombatState.HittableEnemies.ToList()
            : cardPlay.Target != null
                ? [cardPlay.Target]
                : [];

        foreach (var enemy in targets)
        {
            await CreatureCmd.Stun(enemy);

            if (!enemy.HasPower<TrackPower>())
            {
                await PowerCmd.Apply<TrackPower>(
                    choiceContext,
                    enemy,
                    1,
                    Owner.Creature,
                    this,
                    false);
            }
        }

        await PowerCmd.Apply<HunterPower>(
            choiceContext,
            Owner.Creature,
            1,
            Owner.Creature,
            this);

        await PowerCmd.Apply<SniperPower>(
            choiceContext,
            Owner.Creature,
            1,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
    }
}