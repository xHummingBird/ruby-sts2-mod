using System.Linq;
using MegaCrit.Sts2.Core.Entities.Players;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Mechanics;

public static class CritManager
{
    private static RubyRelicBase? FindRubyRelic(Player player)
    {
        return player.Relics
            .OfType<RubyRelicBase>()
            .FirstOrDefault();
    }

    public static int GetCritical(Player player)
    {
        return FindRubyRelic(player)?.CurrentCritChance ?? 0;
    }

    public static void AddCriticalStack(Player player, int amount)
    {
        if (amount <= 0)
            return;

        FindRubyRelic(player)?.AddCriticalStack(amount);
    }

    public static void AddCritical(Player player, int amount)
    {
        if (amount <= 0)
            return;

        FindRubyRelic(player)?.AddCritical(amount);
    }

    public static void AddCriticalDamage(Player player, decimal amount)
    {
        if (amount <= 0)
            return;

        FindRubyRelic(player)?.AddCriticalDamage(amount);
    }

    public static void ResetCritical(Player player)
    {
        FindRubyRelic(player)?.ResetCritical();
    }
}
