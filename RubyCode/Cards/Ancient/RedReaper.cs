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

namespace Ruby.RubyCode.Cards.Ancient;

public class RedReaper() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Ancient,
    TargetType.AnyEnemy), IHunterCard
{
protected override bool ShouldGlowGoldInternal => RubyEnhancementManager.IsEnhanced(this);

protected override IEnumerable<DynamicVar> CanonicalVars =>
[
    new DamageVar(20m, ValueProp.Move)
];

protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<HunterPower>()
    ];

protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
{
    var ownerCreature = Owner?.Creature;
    CenterCardCinematic.Start(RunManager.Instance.NetService.NetId);
    if (ownerCreature != null && Owner?.Character is Character.Ruby ruby)
    {
            AudioHelper.PlayCustom("red_reaper.wav");
            SfxCmd.Play("res://Ruby/sfx/dash.wav", 0.7f);
            ruby.PlayAnimation(ownerCreature, "red_reaper");
            await Task.Delay(150);
            await ruby.DashTo(ownerCreature, play.Target!, distance: 0f, durationSeconds: 0.05F, overrideAnim: "red_reaper");
            RubyExtensions.CombatHelpers.RubyFakeHit(ownerCreature, play.Target,
                attackSfx: "res://Ruby/sfx/scythe_hit.wav", hitVfx: "scythe_hit");
            await Task.Delay(450);
            SfxCmd.Play("res://Ruby/sfx/red_reaper_hit.wav", 0.8f);
            await Task.Delay(83);
            ruby.PlayVfxOnTarget(
                play.Target!,
                "res://Ruby/scenes/vfx.tscn",
                "scythe_hit"
            );
            await CommonActions.CardAttack(this, play)
                .WithHitFx(null, "res://Ruby/sfx/scythe_hit.wav")
                .Execute(choiceContext);
            await Task.Delay(350);
            await ruby.Retreat(ownerCreature, duration: 0.2F);
    }
    else  await CommonActions.CardAttack(this, play)
        .WithHitFx(null, "res://Ruby/sfx/slash_1.wav")
        .Execute(choiceContext);
    CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5m);
    }
}
