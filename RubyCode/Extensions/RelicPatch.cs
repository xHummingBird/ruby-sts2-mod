using HarmonyLib;
using Ruby.RubyCode.Cards.Ancient;
using Ruby.RubyCode.Relics;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using Ruby.RubyCode.Cards.Basic;

namespace Ruby.RubyCode.Extensions;

[HarmonyPatch(typeof(TouchOfOrobas), "GetUpgradedStarterRelic")]
internal static class RubyTouchOfOrobasPatch
{
    private static void Postfix(RelicModel starterRelic, ref RelicModel __result)
    {
        if (starterRelic is CrescentRose)
        {
            __result = ModelDb.Relic<RedCrescent>().ToMutable();
        }
    }
}

// ============================================================
// REGISTER RUBY TRANSCENDENCE UPGRADES
// ============================================================

[HarmonyPatch(
    typeof(ArchaicTooth),
    "TranscendenceUpgrades",
    MethodType.Getter)]
internal static class RubyArchaicToothTranscendencePatch
{
    [HarmonyPostfix]
    private static void Postfix(
        ref Dictionary<ModelId, CardModel> __result)
    {
        __result[ModelDb.Card<LunarEdge>().Id] =
            ModelDb.Card<RedReaper>();

        __result[ModelDb.Card<DustRound>().Id] =
            ModelDb.Card<TriBlast>();
    }
}

// ============================================================
// RANDOM RUBY STARTER SELECTION
// ============================================================

[HarmonyPatch(
    typeof(ArchaicTooth),
    "GetTranscendenceStarterCard")]
internal static class RubyArchaicToothSelectionPatch
{
    [HarmonyPrefix]
    private static bool Prefix(
        ArchaicTooth __instance,
        Player player,
        ref CardModel? __result)
    {
        // Preserve vanilla behavior for other characters.
        if (player.Character is not Character.Ruby)
            return true;

        // ========================================================
        // REUSE SAVED SELECTION
        // ========================================================

        if (__instance.StarterCard != null)
        {
            CardModel savedCard =
                CardModel.FromSerializable(
                    __instance.StarterCard);

            __result =
                player.Deck.Cards.FirstOrDefault(
                    card => card.Id == savedCard.Id);

            // Never reroll once SetupForPlayer has selected a card.
            return false;
        }

        // ========================================================
        // FIND ELIGIBLE RUBY STARTER CARDS
        // ========================================================

        var lunarEdgeId =
            ModelDb.Card<LunarEdge>().Id;

        var dustRoundId =
            ModelDb.Card<DustRound>().Id;

        var candidates =
            player.Deck.Cards
                .Where(card =>
                    card.Id == lunarEdgeId ||
                    card.Id == dustRoundId)
                .ToList();

        if (candidates.Count == 0)
        {
            __result = null;
            return false;
        }

        // ========================================================
        // RANDOMLY SELECT ONE
        // ========================================================

        int randomIndex =
            player.RunState.Rng.CombatCardSelection.NextInt(
                0,
                candidates.Count - 1);

        __result =
            candidates[randomIndex];

        return false;
    }
}

[HarmonyPatch(typeof(DustyTome), nameof(DustyTome.SetupForPlayer))]
public static class RubyDustyTomeSetupPatch
{
    [HarmonyPostfix]
    public static void Postfix(DustyTome __instance, Player player)
    {
        if (player.Character is not Character.Ruby)
            return;

        __instance.AncientCard = ModelDb.Card<SilverEyes>().Id;
    }
}


[HarmonyPatch(typeof(DustyTome), nameof(DustyTome.AfterObtained))]
public static class RubyDustyTomePatch
{
    [HarmonyPrefix]
    public static void Prefix(DustyTome __instance)
    {
        if (__instance.Owner?.Character is not Character.Ruby)
            return;
        
        __instance.AncientCard = ModelDb.Card<SilverEyes>().Id;
    }
}