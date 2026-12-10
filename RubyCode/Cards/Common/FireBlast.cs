using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Common;

public class FireBlast() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy), ISniperCard
{
    protected override bool ShouldGlowGoldInternal =>
        RubyEnhancementManager.IsEnhanced(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9m, ValueProp.Move),
        new PowerVar<VulnerablePower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SniperPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        bool enhanced =
            RubyEnhancementManager.IsEnhanced(this);

        if (ownerCreature != null &&
            Owner?.Character is Character.Ruby ruby)
        {
            AudioHelper.PlayRandomGun();

            ruby.PlayAnimation(
                ownerCreature,
                "gun_prepare");

            await Task.Delay(200);

            SfxCmd.Play(
                "res://Ruby/sfx/gun_2.wav",
                0.7f);

            await Task.Delay(67);

            ruby.PlayAnimation(
                ownerCreature,
                "gun_shoot");

            await ruby.PlayProjectile(
                ownerCreature,
                play.Target,
                "gun_projectile",
                new Vector2(150, 0),
                150,
                0.1f);

            SfxCmd.Play(
                "res://Ruby/sfx/gun_1.wav",
                0.7f);

            ruby.PlayVfxOnTarget(
                play.Target!,
                "res://Ruby/scenes/vfx.tscn",
                "fire_hit");

            await CommonActions.CardAttack(this, play)
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/from_killia/fire_impact (2).wav")
                .Execute(choiceContext);

            await Task.Delay(100);

            ruby.PlayAnimation(
                ownerCreature,
                "gun_end");

            await Task.Delay(333);
        }
        else
        {
            await CommonActions.CardAttack(this, play)
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/from_killia/fire_impact (2).wav")
                .Execute(choiceContext);
        }

        if (enhanced && play.Target != null)
        {
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                play.Target,
                DynamicVars["VulnerablePower"].BaseValue,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["VulnerablePower"].UpgradeValueBy(1m);
    }
}