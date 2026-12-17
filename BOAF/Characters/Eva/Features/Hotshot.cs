using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using HarmonyLib;
using Nickel;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class HotshotManager : IKokoroApi.IV2.IStatusRenderingApi.IHook
{

	public HotshotManager()
	{
		ModEntry.Instance.KokoroApi.StatusRendering.RegisterHook(this);
		ModEntry.Instance.Helper.Events.RegisterBeforeArtifactsHook(nameof(Artifact.OnTurnStart), (State state, Combat combat) =>
		{
			if (!combat.isPlayerTurn)
				return;

			var stacks = state.ship.Get(ModEntry.Instance.HotshotStatus.Status);
			if (stacks <= 0)
				return;

			combat.Queue(new AStatus(){status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = stacks, targetPlayer = true});
		});
	}
}
