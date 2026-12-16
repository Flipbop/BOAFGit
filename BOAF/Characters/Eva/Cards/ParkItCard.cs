using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using daisyowl.text;
using Shockah.Kokoro;


namespace Flipbop.BOAF;

internal sealed class ParkItCard : Card, IRegisterable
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
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/Overuse.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","card", "ParkIt", "name"]).Localize
		});
	}

	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = upgrade == Upgrade.A ?  0 : 1,
			description =
				ModEntry.Instance.Localizations.Localize([
					"Eva", "card", "ParkIt", "description", upgrade.ToString()
				]),
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
			{
			
				Upgrade.B =>
				[
					new AMove() {isRandom = true, dir = 3, targetPlayer = true},
					new AAddCard() {destination = CardDestination.Hand, card = new TrashAnchor() {upgrade = Upgrade.A, exhaustOverride = true}}
				],
				_ =>
				[
					new AAddCard() {destination = CardDestination.Hand, card = new TrashAnchor() {upgrade = Upgrade.A, exhaustOverride = true}}
				]
			
		};

}

