using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;

namespace Flipbop.BOAF;

internal sealed class ResidualFuelArtifact : Artifact, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("ResidualFuel", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = ModEntry.Instance.EvaDeck.Deck,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!)
			},
			Sprite = helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Eva/Artifacts/ResidualFuel.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "ResidualFuel", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "ResidualFuel", "description"]).Localize
		});
	}

	
}
