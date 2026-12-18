using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace Flipbop.BOAF;

internal sealed class PilotsHelmetArtifact : Artifact, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("PilotsHelmet", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = ModEntry.Instance.EvaDeck.Deck,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!)
			},
			Sprite = helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Eva/Artifacts/PilotsHelmet.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "PilotsHelmet", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "PilotsHelmet", "description"]).Localize
		});
		
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(AMove), nameof(AMove.Begin)),
			prefix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Check_Position_Postfix))
		);
	}

	
	public static void Check_Position_Postfix(State s, Combat c)
	{
		if (ModEntry.Instance.helper.ModData.GetModDataOrDefault<bool>(s, "usedHelmet"))
			return;
		if (s.ship.x <= (c.otherShip.x + c.otherShip.parts.Count - 1) || (s.ship.parts.Count - 1) >= c.otherShip.x)
			return;
		c.QueueImmediate(new AStatus() {status = Status.shield, statusAmount = 3, targetPlayer = true});
		ModEntry.Instance.helper.ModData.SetModData<bool>(s, "usedHelmet", true);
	}

	public override void OnCombatStart(State state, Combat combat)
	{
		base.OnCombatStart(state, combat);
		ModEntry.Instance.helper.ModData.SetModData<bool>(state, "usedHelmet", false);

	}
}
