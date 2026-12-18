using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace Flipbop.BOAF;

internal sealed class AdrenalineShotArtifact : Artifact, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("AdrenalineShot", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = ModEntry.Instance.EvaDeck.Deck,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!)
			},
			Sprite = helper.Content.Sprites.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Eva/Artifacts/AdrenalineShot.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "AdrenalineShot", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["Eva","artifact", "AdrenalineShot", "description"]).Localize
		});
	}

	public bool used;
	public bool converted;
	
	public override void OnPlayerLoseHull(State state, Combat combat, int amount)
	{
		base.OnPlayerLoseHull(state, combat, amount);
		if (!used)
		{
			combat.QueueImmediate(new AStatus() { status = Status.evade, statusAmount = 3, targetPlayer = true });
			used = true;
		}
	}

	public override void OnTurnStart(State state, Combat combat)
	{
		base.OnTurnStart(state, combat);
		if (!combat.isPlayerTurn)
			return;
		if (converted)
		{
			int evadeCount = state.ship.Get(Status.evade);
			if (evadeCount > 3)
				evadeCount = 3;
			if (evadeCount == 3)
			{
				combat.QueueImmediate(new AHeal(){healAmount = 1, targetPlayer = true});
			}
			combat.QueueImmediate(new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = evadeCount, targetPlayer = true});
			combat.QueueImmediate(new AStatus() {status = Status.evade, statusAmount = -3, targetPlayer = true});
			
		} else if (used)
		{
			converted = true;
		}
	}

	public override void OnCombatStart(State state, Combat combat)
	{
		base.OnCombatStart(state, combat);
		converted = false;
		used = false;
	}
}
