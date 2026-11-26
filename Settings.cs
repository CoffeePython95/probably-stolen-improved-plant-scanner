namespace ImprovedPlantScanner;

/// <summary>
/// Mod settings exposed through the game's ModConfig system.
/// </summary>
internal static class Settings
{
    private static ConfigEntry<bool> enabled;

    internal static void Initialize()
    {
        ModConfig config = ModHelper.GetConfig(ModEntry.ModId);
        enabled = config.Define(
            "enabled",
            true,
            "Plant scanner",
            () => "Improved plant scanner",
            () => "Double-click the plant analyser to toggle its readout in plant tooltips. Activate it on a seed or a hydroponic to open the detailed analysis.");
    }

    internal static bool Enabled => enabled == null || enabled.Value;
}
