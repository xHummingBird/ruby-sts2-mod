using System.Diagnostics;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Ruby.RubyCode.Extensions;
using Ruby.RubyCode.Mechanics;
using Ruby.RubyCode.Powers;

namespace Ruby.RubyCode.Cards.Common;

public class Reap() : RubyCard(
    1,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy), IHunterCard
{
    protected override bool ShouldGlowGoldInternal =>
        RubyEnhancementManager.IsEnhanced(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(4m, ValueProp.Move),
        new HitCountVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<HunterPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        bool enhanced =
            RubyEnhancementManager.IsEnhanced(this);

        CenterCardCinematic.Start(
            RunManager.Instance.NetService.NetId);

        if (ownerCreature != null &&
            Owner?.Character is Character.Ruby ruby)
        {
            Stopwatch stopwatch =
                Stopwatch.StartNew();

            AudioHelper.PlayRandomPhrase();

            // =====================================================
            // 0.000 - DASH
            // =====================================================

            await ruby.DashTo(
                ownerCreature,
                play.Target!,
                distance: 250f,
                durationSeconds: 0.2f,
                overrideAnim: "combo");

            // =====================================================
            // 0.200 - FIRST SWING
            // =====================================================

            SfxCmd.Play(
                "res://Ruby/sfx/scythe_swing.wav",
                0.7f);

            int hitIndex = 0;

            Creature? currentTarget = null;

            // =====================================================
            // TWO-HIT ATTACK
            // =====================================================

            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(
                    DynamicVars.HitCount.IntValue)
                .FromCard(this, play)
                .Targeting(play.Target)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0f, 0f)
                .WithHitVfxNode(target =>
                {
                    currentTarget = target;
                    hitIndex++;

                    return null;
                })
                .BeforeDamage(async () =>
                {
                    if (currentTarget == null)
                        return;

                    if (hitIndex == 1)
                    {
                        // 0.250 - FIRST HIT

                        await WaitUntil(
                            stopwatch,
                            250);
                    }
                    else if (hitIndex == 2)
                    {
                        // 0.550 - SECOND SWING

                        await WaitUntil(
                            stopwatch,
                            550);

                        SfxCmd.Play(
                            "res://Ruby/sfx/scythe_swing.wav",
                            0.7f);

                        // 0.600 - SECOND HIT

                        await WaitUntil(
                            stopwatch,
                            600);
                    }

                    SfxCmd.Play(
                        "res://Ruby/sfx/scythe_hit.wav");

                    ruby.PlayVfxOnTarget(
                        currentTarget,
                        "res://Ruby/scenes/vfx.tscn",
                        "scythe_hit");
                })
                .Execute(choiceContext);

            stopwatch.Stop();

            // =====================================================
            // RETREAT
            // =====================================================
            await Task.Delay(100);
            await ruby.Retreat(
                ownerCreature,
                duration: 0.2f);
        }
        else
        {
            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(
                    DynamicVars.HitCount.IntValue)
                .FromCard(this, play)
                .Targeting(play.Target)
                .Execute(choiceContext);
        }

        CenterCardCinematic.End(
            RunManager.Instance.NetService.NetId);

        // =========================================================
        // ENHANCED: PLAY RANDOM ATTACK
        // =========================================================

        if (!enhanced)
            return;

        CardModel? randomAttack =
            PileType.Draw.GetPile(Owner).Cards
                .Where(card =>
                    card.Type == CardType.Attack &&
                    !card.Keywords.Contains(
                        CardKeyword.Unplayable))
                .ToList()
                .StableShuffle(
                    Owner.RunState.Rng.CombatCardSelection)
                .FirstOrDefault();

        // Match Uproar's fallback behavior.
        if (randomAttack == null)
        {
            randomAttack =
                PileType.Draw.GetPile(Owner).Cards
                    .Where(card =>
                        card.Type == CardType.Attack)
                    .ToList()
                    .StableShuffle(
                        Owner.RunState.Rng.CombatCardSelection)
                    .FirstOrDefault();
        }

        if (randomAttack == null)
            return;

        if (IsUpgraded &&
            randomAttack.IsUpgradable)
        {
            CardCmd.Upgrade(randomAttack);
        }
        
        if (Owner.Creature.HasPower<SniperPower>())
            await PowerCmd.Remove<SniperPower>(Owner.Creature);
        if (Owner.Creature.HasPower<HunterPower>())
            await PowerCmd.Remove<HunterPower>(Owner.Creature);
        await CardCmd.AutoPlay(
            choiceContext,
            randomAttack,
            null);
    }

    // =============================================================
    // ANIMATION TIMING HELPER
    // =============================================================

    private static async Task WaitUntil(
        Stopwatch stopwatch,
        int targetMilliseconds)
    {
        long remaining =
            targetMilliseconds -
            stopwatch.ElapsedMilliseconds;

        if (remaining > 0)
        {
            await Task.Delay(
                (int)remaining);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1m);
    }
}