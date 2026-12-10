using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Uncommon;

public class MagneticBlast() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AllEnemies), ISniperCard
{
    private bool HasSingleEnemy =>
        CombatState.HittableEnemies.Count == 1;

    private bool HasEnhancedBonus =>
        RubyEnhancementManager.IsEnhanced(this) &&
        HasSingleEnemy;

    protected override bool ShouldGlowGoldInternal =>
        HasEnhancedBonus;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(8m),

        new ExtraDamageVar(4m),

        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((card, _) =>
                card is MagneticBlast magneticBlast &&
                magneticBlast.HasEnhancedBonus
                    ? 1m
                    : 0m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SniperPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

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

            await DamageCmd.Attack(
                    DynamicVars.CalculatedDamage.BaseValue)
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
                    DynamicVars.CalculatedDamage.BaseValue)
                .FromCard(this, play)
                .TargetingAllOpponents(CombatState)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(4m);
        DynamicVars.ExtraDamage.UpgradeValueBy(4m);
    }
}