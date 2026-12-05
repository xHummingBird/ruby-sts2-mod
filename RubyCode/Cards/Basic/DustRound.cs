using System;
using BaseLib.Utils;
using Ruby.RubyCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Cards;
using Ruby.RubyCode.Powers;
using Ruby.RubyCode.Mechanics;

namespace Ruby.RubyCode.Cards.Basic;

public class DustRound() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Basic,
    TargetType.AnyEnemy
), ISniperCard
{
    public bool EnhancedOnPlay { get; set; }

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        EnhancedOnPlay = Owner.Creature.HasPower<SniperPower>();
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx(null)
            .Execute(choiceContext);
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != this)
            return;

        if (EnhancedOnPlay)
        {
            await OnEnhancedPlay(choiceContext, cardPlay);
            return;
        }

        await PowerCmd.Apply<SniperPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, cardPlay.Card);
    }

    public Task OnEnhancedPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        return PowerCmd.Apply<TrackPower>(choiceContext, cardPlay.Target!, 1m, Owner.Creature, cardPlay.Card);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}