using System;
using HarmonyLib;
using UnityEngine;

namespace ImprovedPlantScanner;

/// <summary>
/// Harmony patches applied automatically by the game's loader.
/// </summary>

// Hook the plant analyser item when it is created with the toggle behaviour and
// the hydroponic targeting convenience.
[HarmonyPatch(typeof(HydroponicDirectory), "PlantAnalyser", new Type[] { })]
internal static class PlantAnalyserCreatedPatch
{
    [HarmonyPostfix]
    internal static void Postfix(GameItem __result)
    {
        PatchGuard.Safe("plant analyser setup", () =>
        {
            PlantAnalyserMode.Attach(__result);
            PlantAnalyserTargets.Attach(__result);
        });
    }
}

// Reset the active flag once per second before each item's one-second hook,
// mirroring how the gene scanner re-asserts its state.
[HarmonyPatch(typeof(EmporiumEntry), "OneSecPrefixFunction", new Type[] { })]
internal static class PlantAnalyserTickPatch
{
    [HarmonyPostfix]
    internal static void Postfix()
    {
        PatchGuard.Safe("plant analyser tick reset", PlantAnalyserMode.Reset);
    }
}

// Double-clicking the plant analyser toggles the tooltip mode. The old
// targeting use stays available from the context menu's Activate action.
[HarmonyPatch(typeof(ItemMouseDoubleClickHandler), "DoubleClickAction", new Type[] { typeof(GameItem), typeof(Vector2) })]
internal static class PlantAnalyserDoubleClickPatch
{
    [HarmonyPrefix]
    internal static bool Prefix(GameItem newItem)
    {
        if (!Settings.Enabled
            || newItem == null
            || !string.Equals(newItem.identifier, "plant_analyser", StringComparison.Ordinal)
            || !newItem.MayToggleSlotItem()
            || !newItem.CanToggleSlotItem())
        {
            return true;
        }

        newItem.ToggleSlotItem();
        return false;
    }
}

// Widen seed tooltips enough for the plant analysis readout, like the gene
// scanner widens them for the genetics readout.
[HarmonyPatch(typeof(PlantGeneticsHelper), "GetTooltipWidth", new Type[] { typeof(GameItem), typeof(int) })]
internal static class PlantAnalyserTooltipWidthPatch
{
    [HarmonyPostfix]
    internal static void Postfix(GameItem item, ref int __result)
    {
        if (!Settings.Enabled
            || !PlantAnalyserMode.IsOn
            || !PlantAnalyserForecast.IsPlantItem(item))
        {
            return;
        }

        __result = Math.Max(__result, 72);
    }
}

// Extend the detailed plant analyser window with the growth score forecast and
// the real contaminant threshold.
[HarmonyPatch(typeof(PlantAnalyserUIManager), "Refresh", new Type[] { })]
internal static class PlantAnalyserRefreshPatch
{
    [HarmonyPostfix]
    internal static void Postfix(PlantAnalyserUIManager __instance)
    {
        PatchGuard.Safe("plant analyser window forecast", () => PlantAnalyserForecast.Append(__instance));
    }
}

internal static class PatchGuard
{
    internal static void Safe(string context, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            try
            {
                ModEntry.Log?.Warning("Patch '" + context + "' failed: " + ex);
            }
            catch
            {
                // Never let logging itself throw.
            }
        }
    }
}
