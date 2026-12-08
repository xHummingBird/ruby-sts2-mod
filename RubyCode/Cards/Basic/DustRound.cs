using System;
using BaseLib.Utils;
using Godot;
using Ruby.RubyCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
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
    TargetType.AnyEnemy), ISniperCard
{
    protected override bool ShouldGlowGoldInternal => RubyEnhancementManager.IsEnhanced(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<TrackPower>(),
        HoverTipFactory.FromPower<SniperPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        if (ownerCreature != null && Owner?.Character is Character.Ruby ruby)
        {
            AudioHelper.PlayRandomGun();
            ruby.PlayAnimation(ownerCreature, "gun_prepare");
            await Task.Delay(200);
            SfxCmd.Play("res://Ruby/sfx/gun_2.wav", 0.7f);
            await Task.Delay(67);
            ruby.PlayAnimation(ownerCreature, "gun_shoot");
            await ruby.PlayProjectile(ownerCreature, play.Target, "gun_projectile", new Vector2(150, 0), 150, 0.1F);
            SfxCmd.Play("res://Ruby/sfx/gun_1.wav", 0.7f);
            ruby.PlayVfxOnTarget(
                play.Target!,
                "res://Ruby/scenes/vfx.tscn",
                "gun_hit"
            );
            await CommonActions.CardAttack(this, play)
                .WithHitFx(null, "res://Ruby/sfx/from_killia/fire_impact (2).wav")
                .Execute(choiceContext);
            await Task.Delay(100);
            ruby.PlayAnimation(ownerCreature, "gun_end");
            await Task.Delay(333);
        }
        else await CommonActions.CardAttack(this, play)
            .WithHitFx(null, "res://Ruby/sfx/from_killia/fire_impact (2).wav")
            .Execute(choiceContext);

        if (RubyEnhancementManager.IsEnhanced(this))
        {
            if (!play.Target.HasPower<TrackPower>())
                await PowerCmd.Apply<TrackPower>(choiceContext, play.Target, 1, ownerCreature, this, false);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
