using System;
using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Flipbop.BOAF;

internal sealed class PendulumArtifact : Artifact, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("Pendulum", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = ModEntry.Instance.EvaDeck.Deck,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!)
			},
			Sprite = helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Eva/Artifacts/Pendulum.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "Pendulum", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "Pendulum", "description"]).Localize
		});
	}

	public override void OnTurnEnd(State state, Combat combat)
	{
		base.OnTurnEnd(state, combat);
		if (combat.isPlayerTurn)
			return;

		if (state.ship.Get(ModEntry.Instance.HoverStatus.Status) > 0)
		{
			combat.Queue(new AStatus(){status = ModEntry.Instance.HoverStatus.Status, statusAmount = 1, targetPlayer = true});
			combat.Queue(new AStatus(){status = ModEntry.Instance.HoverStatus.Status, statusAmount = -1, targetPlayer = true, mode = AStatusMode.Mult});
		} else if (state.ship.Get(ModEntry.Instance.HoverStatus.Status) < 0)
		{
			combat.Queue(new AStatus(){status = ModEntry.Instance.HoverStatus.Status, statusAmount = -1, targetPlayer = true});
			combat.Queue(new AStatus(){status = ModEntry.Instance.HoverStatus.Status, statusAmount = -1, targetPlayer = true, mode = AStatusMode.Mult});
		}
	}
}