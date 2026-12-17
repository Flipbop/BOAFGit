using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;

namespace Flipbop.BOAF;

internal sealed class WhirlygigArtifact : Artifact, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("Whirlygig", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = ModEntry.Instance.EvaDeck.Deck,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!)
			},
			Sprite = helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Eva/Artifacts/Whirlygig.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "Whirlygig", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "Whirlygig", "description"]).Localize
		});
	}

	public override void OnReceiveArtifact(State state)
	{
		base.OnReceiveArtifact(state);
		state.ship.baseEnergy += 1;
	}

	public override void OnTurnEnd(State state, Combat combat)
	{
		base.OnTurnEnd(state, combat);
		if (!combat.isPlayerTurn)
			return;
		combat.QueueImmediate(new AMove(){dir = 1, isRandom = true, targetPlayer = true, artifactPulse = "Whirlygig"});
		combat.QueueImmediate(new AMove(){dir = 1, isRandom = true, targetPlayer = true, artifactPulse = "Whirlygig"});
		combat.QueueImmediate(new AMove(){dir = 1, isRandom = true, targetPlayer = true, artifactPulse = "Whirlygig"});

	}
}
