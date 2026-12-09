using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Basic;

public class StrikeScythe() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Basic,
    TargetType.AnyEnemy), IHunterCard
{
    protected override bool ShouldGlowGoldInternal => RubyEnhancementManager.IsEnhanced(this);
    
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<HunterPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(5m),
        new ExtraDamageVar(2m),

        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((card, _) =>
                card is RubyCard rubyCard &&
                RubyEnhancementManager.IsEnhanced(rubyCard)
                    ? 1m
                    : 0m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var ownerCreature = Owner?.Creature;
        CenterCardCinematic.Start(RunManager.Instance.NetService.NetId);
        if (ownerCreature != null && Owner?.Character is Character.Ruby ruby)
        {
            AudioHelper.PlayRandomAttack();
            await ruby.DashTo(ownerCreature, play.Target!, distance: 250f, durationSeconds: 0.2F, overrideAnim: "attack");
            SfxCmd.Play("res://Ruby/sfx/scythe_swing.wav", 0.7f);
            await Task.Delay(50);
            ruby.PlayVfxOnTarget(
                play.Target!,
                "res://Ruby/scenes/vfx.tscn",
                "scythe_hit"
            );
            await CommonActions.CardAttack(this, play)
                .WithHitFx(null, "res://Ruby/sfx/scythe_hit.wav")
                .Execute(choiceContext);
            await ruby.Retreat(ownerCreature, duration: 0.2F);
        }
        else  await CommonActions.CardAttack(this, play)
            .WithHitFx(null, "res://Ruby/sfx/slash_1.wav")
            .Execute(choiceContext);
        CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3m);
    }
}
