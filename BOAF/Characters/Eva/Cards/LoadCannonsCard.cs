using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using daisyowl.text;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class LoadCannonsCard : Card, IRegisterable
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
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/FactoryReset.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","card", "LoadCannons", "name"]).Localize
		});
	}

	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = 3,
			exhaust = true,
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			Upgrade.A => [
				new AStatus() {status = Status.strafe, statusAmount = 1, targetPlayer = true},
				new AStatus() {status = Status.evade, statusAmount = 1, targetPlayer = true, mode = AStatusMode.Set},
			],
			Upgrade.B => [
				new AStatus() {status = Status.strafe, statusAmount = 2, targetPlayer = true},
				new AStatus() {status = Status.evade, statusAmount = 0, targetPlayer = true, mode = AStatusMode.Set},
				new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 0, targetPlayer = true, mode = AStatusMode.Set},
			],
			_ => [
				new AStatus() {status = Status.strafe, statusAmount = 1, targetPlayer = true},
				new AStatus() {status = Status.evade, statusAmount = 0, targetPlayer = true, mode = AStatusMode.Set},
			]
		};
}
