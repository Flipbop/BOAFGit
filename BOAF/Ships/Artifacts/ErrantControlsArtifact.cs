using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace Flipbop.BOAF;

internal sealed class ErrantControlsArtifact : Artifact, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("ErrantControls", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = Deck.colorless,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!),
			},
			Sprite = helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Ship/Hermes/Artifacts/ErrantControls.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["ship","artifact", "ErrantControls", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["ship","artifact", "ErrantControls", "description"]).Localize
		});
		
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(AStatus), nameof(AStatus.Begin)),
			postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(AStatus_Evade_Check_Postfix))
		);
	}

	public bool used = false;
	
	public static void AStatus_Evade_Check_Postfix(State s, Combat c, AStatus __instance)
	{
		if ((__instance.status == Status.evade || __instance.status == ModEntry.Instance.AfterburnerStatus.Status))
		{
			if (s.EnumerateAllArtifacts().OfType<ErrantControlsArtifact>().FirstOrDefault() is { } a)
			{
				if (!a.used)
				{
					c.QueueImmediate(new AStatus() { status = Status.hermes, statusAmount = 1, targetPlayer = true, artifactPulse = a.Key() });
					a.used = true;
				}
			}
		}
	}

	public override void OnTurnEnd(State state, Combat combat)
	{
		base.OnTurnEnd(state, combat);
		used = false;
	}

	public override void OnCombatStart(State state, Combat combat)
	{
		base.OnCombatStart(state, combat);
		used = false;
	}
}
