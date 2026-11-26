using System;
using System.Reflection;

namespace ImprovedPlantScanner;

/// <summary>
/// Forces the cached item tooltip to be rebuilt after the plant analyser is
/// toggled, so the plant readout appears/disappears immediately.
/// </summary>
internal static class TooltipInvalidator
{
    private static FieldInfo tooltipCacheField;

    internal static void Invalidate()
    {
        try
        {
            if (OverlayHandler.current == null)
            {
                return;
            }

            if (tooltipCacheField == null)
            {
                tooltipCacheField = typeof(OverlayHandler).GetField("previousRichTextCache", BindingFlags.NonPublic | BindingFlags.Instance);
            }

            tooltipCacheField?.SetValue(OverlayHandler.current, null);
        }
        catch (Exception ex)
        {
            ModEntry.Log?.Warning("Could not invalidate tooltip cache: " + ex);
        }
    }
}
