using BaseLib.Utils;
using Godot;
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

namespace Ruby.RubyCode.Cards.Rare;

public class BuzzsawBlast() : RubyCard(
    2,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AllEnemies), ISniperCard
{
    protected override bool ShouldGlowGoldInternal =>
        RubyEnhancementManager.IsEnhanced(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(16m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SniperPower>(),
        HoverTipFactory.FromPower<TrackPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        CenterCardCinematic.Start(
            RunManager.Instance.NetService.NetId);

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

            // =====================================================
            // FIRE PROJECTILES AT ALL ENEMIES SIMULTANEOUSLY
            // =====================================================

            var targets =
                CombatState.HittableEnemies.ToList();

            var projectileTasks = targets
                .Select(target =>
                    ruby.PlayProjectile(
                        ownerCreature,
                        target,
                        "gun_projectile",
                        new Vector2(150, 0),
                        150,
                        0.1f))
                .ToArray();

            await Task.WhenAll(projectileTasks);

            // =====================================================
            // IMPACT
            // =====================================================

            SfxCmd.Play(
                "res://Ruby/sfx/gun_1.wav",
                0.7f);

            foreach (var target in targets)
            {
                ruby.PlayVfxOnTarget(
                    target,
                    "res://Ruby/scenes/vfx.tscn",
                    "gun_hit");
            }

            // =====================================================
            // ACTUAL DAMAGE
            // =====================================================

            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .FromCard(this, play)
                .TargetingAllOpponents(CombatState)
                .WithNoAttackerAnim()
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
            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .FromCard(this, play)
                .TargetingAllOpponents(CombatState)
                .WithNoAttackerAnim()
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/from_killia/fire_impact (2).wav")
                .Execute(choiceContext);
        }

        CenterCardCinematic.End(
            RunManager.Instance.NetService.NetId);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5m);
    }
}