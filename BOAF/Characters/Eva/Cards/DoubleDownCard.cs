using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using daisyowl.text;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class DoubleDownCard : Card, IRegisterable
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
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/HeavyArmoring.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","card", "DoubleDown", "name"]).Localize
		});
	}

	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = 1,
			retain = upgrade == Upgrade.A,
			description =
				ModEntry.Instance.Localizations.Localize([
					"Eva", "card", "DoubleDown", "description", upgrade.ToString()
				]),
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=>upgrade switch
		{
			Upgrade.B => [
				new AStatus() {status = ModEntry.Instance.HoverStatus.Status, statusAmount = 3, mode = AStatusMode.Mult, targetPlayer = true}
			],
			_ => [
				new AStatus() {status = ModEntry.Instance.HoverStatus.Status, statusAmount = 2, mode = AStatusMode.Mult, targetPlayer = true}
			]
		};
}
