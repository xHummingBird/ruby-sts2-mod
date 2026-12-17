using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;

namespace Ruby.RubyCode.Cards.Rare;

public class Rinforzando() : RubyCard(
    3,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(15m, ValueProp.Move)
    ];

    // =========================================================
// COST REDUCTION
// =========================================================

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this)
            return Task.CompletedTask;

        if (IsClone)
            return Task.CompletedTask;

        int cardsPlayedThisTurn =
            CombatManager.Instance.History.CardPlaysFinished.Count(
                entry =>
                    entry.CardPlay.Card.Owner == Owner &&
                    entry.HappenedThisTurn(CombatState));

        ReduceCostBy(cardsPlayedThisTurn);

        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
            return Task.CompletedTask;

        ReduceCostBy(1);

        return Task.CompletedTask;
    }

    private void ReduceCostBy(int amount)
    {
        if (amount <= 0)
            return;

        EnergyCost.AddThisTurn(-amount);
    }

    // =========================================================
    // PLAY
    // =========================================================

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
            AudioHelper.PlayRandomSlash();

            // Scythe Animation C
            await ruby.DashTo(
                ownerCreature,
                play.Target!,
                distance: 250f,
                durationSeconds: 0.2f,
                overrideAnim: "attack_3");

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing.wav",
                0.7f);

            await Task.Delay(50);

            ruby.PlayVfxOnTarget(
                play.Target!,
                "res://Ruby/scenes/vfx.tscn",
                "scythe_hit");

            await CommonActions.CardAttack(this, play)
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/scythe_hit.wav")
                .Execute(choiceContext);

            await ruby.Retreat(
                ownerCreature,
                duration: 0.2f);
        }
        else
        {
            await CommonActions.CardAttack(this, play)
                .WithHitFx(
                    null,
                    "res://Ruby/sfx/slash_1.wav")
                .Execute(choiceContext);
        }

        CenterCardCinematic.End(
            RunManager.Instance.NetService.NetId);
    }

    // =========================================================
    // UPGRADE
    // =========================================================

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}