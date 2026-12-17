using HarmonyLib;
using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Flipbop.BOAF;

internal sealed class PropellerEngineArtifact : Artifact, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("PropellerEngine", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = ModEntry.Instance.EvaDeck.Deck,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!)
			},
			Sprite = helper.Content.Sprites
				.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Eva/Artifacts/PropellerEngine.png"))
				.Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva", "artifact", "PropellerEngine", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["Eva", "artifact", "PropellerEngine", "description"])
				.Localize
		});
	}

	public override void OnCombatStart(State state, Combat combat)
	{
		base.OnCombatStart(state, combat);
		combat.Queue(new AStatus(){status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 2, targetPlayer = true});
		combat.Queue(new AStatus(){status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 1, targetPlayer = true});
	}
}
