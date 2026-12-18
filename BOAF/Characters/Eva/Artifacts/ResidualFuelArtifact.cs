using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class ResidualFuelArtifact : Artifact, IRegisterable, IKokoroApi.IV2.IEvadeHookApi.IHook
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

	public bool used = false;
	
	public void AfterEvade(IKokoroApi.IV2.IEvadeHookApi.IHook.IAfterEvadeArgs args)
	{
		if (ModEntry.Instance.Helper.Utilities.Unproxy(args.Entry) != ModEntry.Instance.Helper.Utilities.Unproxy(ModEntry.Instance.KokoroApi.EvadeHook.DefaultAction))
			return;
		if (ModEntry.Instance.Helper.Utilities.Unproxy(args.PaymentOption) != ModEntry.Instance.Helper.Utilities.Unproxy(ModEntry.Instance.KokoroApi.EvadeHook.DefaultActionPaymentOption))
			return;
		if (used)
			return;

		args.Combat.Queue(new AStatus(){status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 1, targetPlayer = true});
		used = true;
	}

	public override void OnTurnStart(State state, Combat combat)
	{
		base.OnTurnStart(state, combat);
		used = false;
	}
}
