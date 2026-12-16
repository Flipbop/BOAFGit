using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class SpeedIsKeyCard : Card, IRegisterable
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
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/CannonConstructor.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva", "card", "SpeedIsKey", "name"]).Localize
		});
	}

	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = 2,
			exhaust = upgrade != Upgrade.B
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			Upgrade.A => [
				new AStatus() {status = Status.hermes, statusAmount = 2, targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 2, targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 2, targetPlayer = true},
			],
			_ => [
				new AStatus() {status = Status.hermes, statusAmount = 2, targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 2, targetPlayer = true},
			]
		};
}
