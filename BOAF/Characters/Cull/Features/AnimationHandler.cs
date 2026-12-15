using Nickel;
using HarmonyLib;
using System.Runtime.CompilerServices;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;

namespace Flipbop.BOAF;

[HarmonyPatch]
internal class AnimationHandler
{
    public static ModEntry Instance => ModEntry.Instance;
    
    private static void DrawFace_Prefix(G g, Character __instance, ref string animTag, bool mini = false)
    {
        UpdateCharacterVariant(g.state);

        // Only do the following for the Cull character
        if (__instance.type == ModEntry.Instance.CullDeck.Deck.Key())
        {
            // Change the animation to whatever we'd like to display
            animTag = getTag(animTag);
        }
    }

    private static Dictionary<string, string> defaultAnim = new Dictionary<string, string>();
    private static Dictionary<string, string> femAnim = new Dictionary<string, string>();


    static AnimationHandler()
    {
        // Populate default animations
        defaultAnim["neutral"]  = "neutral";
        defaultAnim["mini"]     = "mini";
        defaultAnim["squint"]   = "squint";
        defaultAnim["gameover"] = "gameover";
        defaultAnim["glow"] = "glow";
        defaultAnim["nervous"] = "nervous";
        defaultAnim["angry"] = "angry";
        defaultAnim["tear"] = "tear";
        defaultAnim["sad"] = "sad";
        defaultAnim["sob"] = "sob";
        
        // Populate fem animations
        femAnim["neutral"]  = "neutralF";
        femAnim["mini"]     = "miniF";
        femAnim["squint"]   = "squintF";
        femAnim["gameover"] = "gameoverF";
        femAnim["glow"] = "glowF";
        femAnim["nervous"] = "nervousF";
        femAnim["angry"] = "angryF";
        femAnim["tear"] = "tearF";
        femAnim["sad"] = "sadF";
        femAnim["sob"] = "sobF";
        
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Character), nameof(Character.DrawFace)),
            postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(DrawFace_Prefix))
        );
    }

    private static string getTag(string originalTag)
    {
        switch (ModEntry.Instance.currCharVariant){
            case ModEntry.CharacterVariant.Default:
                return defaultAnim[originalTag];

            case ModEntry.CharacterVariant.FemVariant:
                return femAnim[originalTag];

            default:
                return defaultAnim[originalTag];
        }
    }

    public static void UpdateCharacterVariant(State s)
    {
        // Check for Fem Cull setting
        bool femOn = false;
        if (ModEntry.Instance.ModSettings.femCull)
        {
            femOn = true;
        }

        // Apply the correct character variant
        if (femOn)
        {
            ModEntry.Instance.currCharVariant = ModEntry.CharacterVariant.FemVariant;
        }
        else
        {
            ModEntry.Instance.currCharVariant = ModEntry.CharacterVariant.Default;
        }
    }
}