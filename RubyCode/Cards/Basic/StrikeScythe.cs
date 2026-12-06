using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Cards.Basic;

public class StrikeScythe() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Basic,
    TargetType.AnyEnemy), IHunterCard
{
    protected override bool ShouldGlowGoldInternal => RubyEnhancementManager.IsEnhanced(this);
    
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new DamageVar(5, ValueProp.Move)
        ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx(null)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}