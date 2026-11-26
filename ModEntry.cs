using System;

namespace ImprovedPlantScanner;

/// <summary>
/// Improved Plant Scanner: turns the plant analyser into a toggle tool with a
/// tooltip readout and forecasts the plant's health in the detailed analyser
/// window.
/// </summary>
public sealed class ModEntry : IMod
{
    internal const string ModId = "improved_plant_scanner";

    internal static bool Enabled { get; private set; }

    internal static ModLog Log { get; private set; }

    public void Init(ModManifest manifest)
    {
        Log = new ModLog(manifest);
        try
        {
            Settings.Initialize();
        }
        catch (Exception ex)
        {
            Log.Error("Could not initialize settings: " + ex);
        }
    }

    public void OnEnable()
    {
        if (Enabled)
        {
            return;
        }

        Enabled = true;
        ModHook.OnCreateTooltipLate += OnTooltipLate;
        Log.Log("Improved Plant Scanner enabled.");
    }

    public void OnDisable()
    {
        Enabled = false;
        ModHook.OnCreateTooltipLate -= OnTooltipLate;
        Log.Log("Improved Plant Scanner disabled.");
    }

    private static void OnTooltipLate(RichTextBuilder builder, GameItem item)
    {
        if (!Enabled || builder == null || item == null)
        {
            return;
        }

        try
        {
            PlantAnalyserForecast.Render(builder, item);
        }
        catch (Exception ex)
        {
            Log.Warning("Could not render plant analysis for '" + (item.identifier ?? "?") + "': " + ex);
        }
    }
}
