using MegaCrit.Sts2.Core.Entities.Players;
using Ruby.RubyCode.Powers;
using Ruby.RubyCode.Relics;

namespace Ruby.RubyCode.Mechanics;

public static class CrescentMasteryManager
{
    private static RubyRelicBase? FindRubyRelic(Player player)
    {
        return player.Relics
            .OfType<RubyRelicBase>()
            .FirstOrDefault();
    }

    public static int GetPetal(Player player)
    {
        return FindRubyRelic(player)?.StoredPetal ?? 0;
    }

    public static void SetPetal(Player player, int value)
    {
        FindRubyRelic(player)?.SetPetal(value);
    }

    public static void GainPetal(Player player, int amount)
    {
        if (amount <= 0)
            return;

        SetPetal(player, GetPetal(player) + amount);
    }

    public static bool IsFull(Player player)
    {
        RubyRelicBase? relic = FindRubyRelic(player);

        return relic != null && relic.StoredPetal >= relic.MaxPetal;
    }

    public static void Reset(Player player)
    {
        SetPetal(player, 0);
    }
}
