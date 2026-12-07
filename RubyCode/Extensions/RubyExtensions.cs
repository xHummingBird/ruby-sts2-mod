using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Ruby.RubyCode.Extensions;

public class RubyExtensions
{
    public static class CombatHelpers
    {
        private const string DefaultHitVfxScene =
            "res://Ruby/scenes/vfx.tscn";

        private const string DefaultHitVfx = "scythe_hit";

        public const string NoHitVfx = "__NONE__";

        public static async Task RubyFakeHit(
            Creature attacker,
            Creature target,
            string? attackSfx = null,
            string? hitSfx = null,
            string? hitVfxScene = DefaultHitVfxScene,
            string? hitVfx = null,
            bool playHitVfx = true)
        {
            if (target == null)
                return;

            if (attackSfx != null)
                SfxCmd.Play(attackSfx);

            if (hitSfx != null)
                SfxCmd.Play(hitSfx);

            var ruby = attacker.Player.Character as Character.Ruby;

            if (playHitVfx && ruby != null)
            {
                ruby.PlayVfxOnTarget(
                    target,
                    hitVfxScene ?? DefaultHitVfxScene,
                    hitVfx ?? DefaultHitVfx);
            }

            await CreatureCmd.TriggerAnim(
                target,
                "Hit",
                0f);

            if (target.Monster?.HasHurtSfx == true)
                SfxCmd.Play(target.Monster.HurtSfx);
        }
    }
}