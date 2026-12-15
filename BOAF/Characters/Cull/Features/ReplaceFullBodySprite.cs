using System.Linq;
using Microsoft.Extensions.Logging;
using Nickel;
using HarmonyLib;
using System;
using static Flipbop.BOAF.CommonDefinitions;


namespace Flipbop.BOAF;

public static class ReplaceFullBodySprite
{
    public static void ApplyPatches(IHarmony harmony, ILogger logger)
    {
        ModEntry.Instance.Harmony.Patch(
            original: typeof(Events).GetMethod(nameof(Events.RunWinWho), AccessTools.all)!,
            postfix: new HarmonyMethod(typeof(ReplaceFullBodySprite), nameof(SwitchFullBody))
        );

    }

    private static void SwitchFullBody()
    {
        if (!BGRunWin.charFullBodySprites.ContainsKey(AmCullDeck)) return;
        if (ModEntry.Instance.ModSettings.femCull)
        {
            BGRunWin.charFullBodySprites[AmCullDeck] = ModEntry.Instance.FemCullFullBody.Sprite;
        }
    }
}