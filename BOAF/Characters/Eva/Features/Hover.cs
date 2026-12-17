using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Nickel;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class HoverManager : IKokoroApi.IV2.IStatusRenderingApi.IHook
{

	public HoverManager()
	{
		ModEntry.Instance.KokoroApi.StatusRendering.RegisterHook(this);
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(Ship), nameof(Ship.CanBeNegative)),
			postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Allow_Negative))
		);
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(AMove), nameof(AMove.Begin)),
			prefix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Force_Direction_Postfix))
		);
	}

	public static void Force_Direction_Postfix(State s, Combat c, AMove __instance)
	{
		if (!__instance.isRandom || s.ship.Get(ModEntry.Instance.HoverStatus.Status) == 0)
			return;

		if (s.ship.Get(ModEntry.Instance.HoverStatus.Status) > 0)
		{
			__instance.isRandom = false;
			__instance.dir = Math.Abs(__instance.dir);
			c.QueueImmediate(new AStatus() {status = ModEntry.Instance.HoverStatus.Status, statusAmount = -1, targetPlayer = true});
		}
		if (s.ship.Get(ModEntry.Instance.HoverStatus.Status) < 0)
		{
			__instance.isRandom = false;
			__instance.dir = -1*Math.Abs(__instance.dir);
			c.QueueImmediate(new AStatus() {status = ModEntry.Instance.HoverStatus.Status, statusAmount = 1, targetPlayer = true});
		}
	}
	
	private static void Allow_Negative(Status status, ref bool __result)
	{
		if (status == ModEntry.Instance.HoverStatus.Status)
			__result = true;
	}
}
