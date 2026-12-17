using System.Collections.Generic;
using Nickel;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace Flipbop.BOAF;

internal static class MomentumExt
{
	public static bool GetHasMomentum(this Card self)
		=> ModEntry.Instance.Helper.ModData.GetModDataOrDefault<bool>(self, "Momentum");
	public static void SetHasMomentum(this Card self, bool value)
		=> ModEntry.Instance.Helper.ModData.SetModData(self, "Momentum", value);
}

internal sealed class MomentumManager
{
	internal static readonly ICardTraitEntry Trait = ModEntry.Instance.MomentumTrait;
	
	public MomentumManager()
	{
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(AMove), nameof(AMove.Begin)),
			prefix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Movement_Counter_Prefix)),
			postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Movement_Counter_Postfix))
		);
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.GetActionsOverridden)),
			postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Add_Movement_Counter_Postfix))
		);
		ModEntry.Instance.Helper.Events.RegisterBeforeArtifactsHook(nameof(Artifact.OnTurnStart), (State state, Combat combat) =>
		{
			if (!combat.isPlayerTurn)
				return;
			ModEntry.Instance.helper.ModData.SetModData<int>(combat, "movementsMade", 0);
		});
	}
	
	public static void Movement_Counter_Prefix(State s, Combat c, AMove __instance, out int __state)
	{
		__state = s.ship.x;
	}
	public static void Movement_Counter_Postfix(State s, Combat c, AMove __instance, in int __state)
	{
		if (s.ship.x == __state)
			return;
		if (__instance.targetPlayer)
		{
			ModEntry.Instance.helper.ModData.SetModData<int>(c, "movementsMade", ModEntry.Instance.helper.ModData.GetModDataOrDefault<int>(c, "movementsMade") +1);
		}
	}
	public static void Add_Movement_Counter_Postfix(Combat c, Card __instance, List<CardAction> __result)
	{
		if (__instance.GetHasMomentum() )
		{
			foreach (CardAction action in __result)
			{
				if (action is AStatus statusAction)
				{
					statusAction.statusAmount += ModEntry.Instance.helper.ModData.GetModDataOrDefault<int>(c, "movementsMade");
				}
			}
		}
	}
}
