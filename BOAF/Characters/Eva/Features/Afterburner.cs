using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;
using FSPRO;
using HarmonyLib;
using Nickel;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class AfterburnerManager : IKokoroApi.IV2.IStatusRenderingApi.IHook
{
	private static readonly UK MoveRandomUk = ModEntry.Instance.Helper.Utilities.ObtainEnumCase<UK>();
	
	public AfterburnerManager()
	{
		ModEntry.Instance.KokoroApi.StatusLogic.RegisterHook(new Hook());

		ModEntry.Instance.KokoroApi.StatusRendering.RegisterHook(this);
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(Combat), nameof(Combat.RenderMoveButtons)),
			postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Combat_RenderMoveButtons_Postfix))
		);
	}
	
	private static void Combat_RenderMoveButtons_Postfix(Combat __instance, G g)
	{
		if (!__instance.isPlayerTurn || g.state.ship.hull <= 0 || __instance.otherShip.hull <= 0)
			return;
		if (g.state.ship.Get(ModEntry.Instance.AfterburnerStatus.Status) <= 0 && g.state.ship.Get(ModEntry.Instance.TempAfterburnerStatus.Status) <= 0)
			return;

		const int buttonWidth = 24;
		const int buttonHeight = 26;
		const int spread = 90;
		const int buttonTop = 110;

		var result = SharedArt.ButtonSprite(g, new Rect(Combat.cardCenter.x + spread + 24, buttonTop, buttonWidth, buttonHeight), MoveRandomUk, ModEntry.Instance.AfterburnerButton.Sprite, ModEntry.Instance.AfterburnerButtonOn.Sprite, onMouseDown: new MouseDownHandler(() =>
		{
			DoRandomMove(g, __instance, 1);
		}));

		if (result.isHover)
		{
			if (g.state.ship.Get(ModEntry.Instance.TempAfterburnerStatus.Status) <= 0)
			{
				g.state.ship.statusEffectPulses[ModEntry.Instance.AfterburnerStatus.Status] = 0.05;
			}
			else
			{
				g.state.ship.statusEffectPulses[ModEntry.Instance.TempAfterburnerStatus.Status] = 0.05;
			}
		}
	}
	
	private static void DoRandomMove(G g, Combat combat, int dir)
	{
		if (!combat.PlayerCanAct(g.state))
			return;

		var isDevOverride = FeatureFlags.Debug && Input.shift;
		if (!isDevOverride && (g.state.ship.Get(ModEntry.Instance.AfterburnerStatus.Status) <= 0 && g.state.ship.Get(ModEntry.Instance.TempAfterburnerStatus.Status) <= 0))
			return;

		var lockdowned = g.state.ship.Get(Status.lockdown) > 0;
		if (!isDevOverride && lockdowned)
		{
			Audio.Play(Event.Status_PowerDown);
			g.state.ship.shake += 1.0;
			return;
		}

		combat.Queue(new AMove { dir = dir, targetPlayer = true, fromEvade = true, isRandom = true});
		if (!isDevOverride)
			g.state.ship.Add(
				g.state.ship.Get(ModEntry.Instance.TempAfterburnerStatus.Status) > 0
					? ModEntry.Instance.TempAfterburnerStatus.Status
					: ModEntry.Instance.AfterburnerStatus.Status, -1);
	}
	
	private sealed class MouseDownHandler(Action @delegate) : OnMouseDown
	{
		public void OnMouseDown(G g, Box b)
			=> @delegate();
	}
	
	private sealed class Hook : IKokoroApi.IV2.IStatusLogicApi.IHook
	{
		public IReadOnlySet<Status> GetStatusesToCallTurnTriggerHooksFor(
			IKokoroApi.IV2.IStatusLogicApi.IHook.IGetStatusesToCallTurnTriggerHooksForArgs args)
		{
			return new HashSet<Status>() {ModEntry.Instance.TempAfterburnerStatus.Status};;
		}
		public bool HandleStatusTurnAutoStep(IKokoroApi.IV2.IStatusLogicApi.IHook.IHandleStatusTurnAutoStepArgs args)
		{
			if (args.Timing != IKokoroApi.IV2.IStatusLogicApi.StatusTurnTriggerTiming.TurnEnd)
				return false;

			args.Amount = 0;
			return false;
		}
	}
}
