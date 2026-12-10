using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Rare;

public class RedRidingHood() : RubyCard(
    1,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<RedRidingHoodPower>(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<TrackPower>(),
        HoverTipFactory.FromPower<RedRidingHoodPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        foreach (var enemy in CombatState.HittableEnemies.ToList())
        {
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

            await PowerCmd.Apply<RedRidingHoodPower>(
                choiceContext,
                enemy,
                DynamicVars["RedRidingHoodPower"].BaseValue,
                Owner.Creature,
                this);
        }
    }
    
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}