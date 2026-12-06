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

    public static int GetMastery(Player player)
    {
        return FindRubyRelic(player)?.StoredMastery ?? 0;
    }

    public static void SetMastery(Player player, int value)
    {
        FindRubyRelic(player)?.SetMastery(value);
    }

    public static void GainMastery(Player player, int amount)
    {
        if (amount <= 0)
            return;

        SetMastery(player, GetMastery(player) + amount);
    }

    public static bool IsFull(Player player)
    {
        RubyRelicBase? relic = FindRubyRelic(player);

        return relic != null && relic.StoredMastery >= relic.MaxMastery;
    }

    public static void Reset(Player player)
    {
        SetMastery(player, 0);
    }
    
    
}
