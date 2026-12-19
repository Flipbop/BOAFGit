using System;
using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Flipbop.BOAF;

internal sealed class HyperdriveFuelArtifact : Artifact, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("HyperdriveFuel", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = Deck.colorless,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!)
			},
			Sprite = helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Ship/Hermes/Artifacts/HyperdriveFuel.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["ship","artifact", "HyperdriveFuel", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["ship","artifact", "HyperdriveFuel", "description"]).Localize
		});
	}

	public int turn = 0;

	public override void OnTurnStart(State state, Combat combat)
	{
		base.OnTurnStart(state, combat);
		if (!combat.isPlayerTurn)
			return;
		turn++;
		if (turn >= 3)
		{
			combat.Queue(new AStatus() { status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 3, targetPlayer = true, artifactPulse = Key()});
			turn = 0;
		}
	}

	public override int? GetDisplayNumber(State s)
	{
		return turn;
	}
}
