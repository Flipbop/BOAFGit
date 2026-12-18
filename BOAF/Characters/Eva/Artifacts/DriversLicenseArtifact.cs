using System.Collections.Generic;
using HarmonyLib;
using Nanoray.PluginManager;
using Nickel;
using System.Linq;
using System.Reflection;

namespace Flipbop.BOAF;

internal sealed class DriversLicenseArtifact : Artifact, IRegisterable
{
	
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("DriversLicense", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = ModEntry.Instance.EvaDeck.Deck,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!)
			},
			Sprite = helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Eva/Artifacts/DriversLicense.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "DriversLicense", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "DriversLicense", "description"]).Localize
		});
		
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(AMove), nameof(AMove.Begin)),
			prefix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Movement_Counter_Prefix)),
			postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Movement_Counter_Postfix))
		);
	}
	
	public static void Movement_Counter_Prefix(State s, Combat c, AMove __instance, out int __state)
	{
		__state = s.ship.x;
	}
	public static void Movement_Counter_Postfix(G g, State s, Combat c, AMove __instance, in int __state)
	{
		if (s.ship.x == __state)
			return;
		if (!g.state.EnumerateAllArtifacts().Any((a) => a is DriversLicenseArtifact))
			return;
		if (__instance.targetPlayer)
		{
			ModEntry.Instance.helper.ModData.SetModData<int>(s, "movementsMadeLicense", ModEntry.Instance.helper.ModData.GetModDataOrDefault<int>(s, "movementsMadeLicense") +1);
			if (ModEntry.Instance.helper.ModData.GetModDataOrDefault<int>(s, "movementsMadeLicense") >= 4)
			{
				c.QueueImmediate(new AAttack() {damage = Card.GetActualDamage(s, 1)});
				ModEntry.Instance.helper.ModData.SetModData<int>(s, "movementsMadeLicense", 0);
			}
		}
	}

	public override void OnReceiveArtifact(State s)
	{
		base.OnReceiveArtifact(s);
		ModEntry.Instance.helper.ModData.SetModData<int>(s, "movementsMadeLicense", 0);
	}
	
	public override int? GetDisplayNumber(State s)
		=> ModEntry.Instance.helper.ModData.GetModDataOrDefault<int>(s, "movementsMadeLicense");
}
