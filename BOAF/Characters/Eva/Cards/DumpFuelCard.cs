using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class DumpFuelCard : Card, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Cards.RegisterCard(MethodBase.GetCurrentMethod()!.DeclaringType!.Name, new()
		{
			CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				deck = ModEntry.Instance.EvaDeck.Deck,
				rarity = ModEntry.GetCardRarity(MethodBase.GetCurrentMethod()!.DeclaringType!),
				upgradesTo = [Upgrade.A, Upgrade.B]
			},
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/ShootingGallery.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva", "card", "DumpFuel", "name"]).Localize
		});
	}

	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = upgrade switch
			{
				Upgrade.A => 1,
				Upgrade.B => 3,
				_ => 2
			},
			exhaust = true
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			Upgrade.B =>
			[
				new AVariableHint() {status = Status.evade},
				new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 2* s.ship.Get(Status.evade), targetPlayer = true, xHint = 2},
				new AStatus() {status = Status.evade, statusAmount = 0, targetPlayer = true, mode = AStatusMode.Set},
			],
			_ =>
			[
				new AVariableHint() {status = Status.evade},
				new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = s.ship.Get(Status.evade), targetPlayer = true, xHint = 1},
				new AStatus() {status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = s.ship.Get(Status.evade), targetPlayer = true, xHint = 1},
				new AStatus() {status = Status.evade, statusAmount = 0, targetPlayer = true, mode = AStatusMode.Set},
			]

		};

}