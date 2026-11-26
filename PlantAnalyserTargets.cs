using System;
using System.Collections.Generic;

namespace ImprovedPlantScanner;

/// <summary>
/// Lets the plant analyser be used on a hydroponic machine, like the Better
/// Scanners convenience.
/// </summary>
internal static class PlantAnalyserTargets
{
    private static bool IsMachine(GameItem item)
    {
        return item != null && item.contentWindow != null && item.IsGameItemType("MACHINE");
    }

    private static bool IsPlant(GameItem item)
    {
        return item != null && item.IsTag("SEED") && !item.IsTag("CONTAINER_TAG");
    }

    private static GameItem FindInMachine(GameItem machine)
    {
        if (!IsMachine(machine) || IsPlant(machine))
        {
            return null;
        }

        List<GameItem> items = GraphUtils.FindAllChildrenType<GameItem>(
            machine.contentWindow,
            IsPlant,
            item => false);

        List<GameItem> growing = items.FindAll(item => item.IsTag(HydroponicHelper.GROWING_TAG));
        if (growing.Count > 0)
        {
            items = growing;
        }

        return items.Count == 1 ? items[0] : null;
    }

    internal static bool MayTarget(GameItem scanner, GameItem target)
    {
        if (!Settings.Enabled || !GeneralHelper.IsItemOwned(scanner))
        {
            return false;
        }

        return FindInMachine(target) != null;
    }

    internal static void Target(GameItem scanner, GameItem target)
    {
        if (!Settings.Enabled)
        {
            return;
        }

        GameItem plant = FindInMachine(target);
        if (plant != null)
        {
            PlantAnalyserUIManager.Instance.OpenUI(plant);
            AudioManager.Instance.Play3("scanner_activate");
        }
    }

    internal static void Attach(GameItem scanner)
    {
        if (scanner == null)
        {
            return;
        }

        scanner.mayItemTargetItemFunc = (Func<GameItem, GameItem, bool>)Delegate.Combine(
            scanner.mayItemTargetItemFunc,
            new Func<GameItem, GameItem, bool>(MayTarget));
        scanner.onItemTargetItemFunc = (Action<GameItem, GameItem>)Delegate.Combine(
            scanner.onItemTargetItemFunc,
            new Action<GameItem, GameItem>(Target));
    }
}
