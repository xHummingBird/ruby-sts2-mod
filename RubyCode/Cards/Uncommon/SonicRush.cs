using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;

namespace Ruby.RubyCode.Cards.Uncommon;

public class SonicRush() : RubyCard(
    2,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(12m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Retain)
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
            AudioHelper.PlayRandomPhrase();

            var targets =
                CombatState.HittableEnemies.ToList();

            var lastEnemy =
                targets.LastOrDefault();

            Task? dashTask = null;

            if (lastEnemy != null)
            {
                // Start dash without awaiting immediately.
                dashTask = ruby.DashTo(
                    ownerCreature,
                    lastEnemy,
                    distance: -300f,
                    durationSeconds: 0.25f,
                    overrideAnim: "dash");
            }

            // 0.200 - Swing
            await Task.Delay(200);

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing.wav",
                0.7f);

            // 0.250 - Hit
            await Task.Delay(50);

            foreach (var target in targets)
            {
                ruby.PlayVfxOnTarget(
                    target,
                    "res://Ruby/scenes/vfx.tscn",
                    "scythe_hit");
            }

            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .FromCard(this, play)
                .TargetingAllOpponents(CombatState)
                .WithNoAttackerAnim()
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/scythe_hit.wav")
                .Execute(choiceContext);

            if (dashTask != null)
            {
                await dashTask;
            }

            await ruby.Retreat(
                ownerCreature,
                duration: 0.2f);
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
                    "res://Ruby/sfx/slash_1.wav")
                .Execute(choiceContext);
        }

        await PowerCmd.Apply<RetainHandPower>(
            choiceContext,
            Owner.Creature,
            1m,
            Owner.Creature,
            this);

        CenterCardCinematic.End(
            RunManager.Instance.NetService.NetId);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}