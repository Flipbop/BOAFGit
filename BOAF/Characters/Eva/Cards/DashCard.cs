using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class DashCard : Card, IRegisterable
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
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/Amplifier.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","card", "Dash", "name"]).Localize
		});
	}

	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = 1,
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			Upgrade.B => [
				new AStatus(){status = ModEntry.Instance.HoverStatus.Status, targetPlayer = true, statusAmount = 3, mode = AStatusMode.Set},
				new AMove() {isRandom = true, dir = 1, targetPlayer = true},
			],
			Upgrade.A => [
				new AMove() {isRandom = true, dir = 2, targetPlayer = true},
				new AStatus(){status = ModEntry.Instance.HoverStatus.Status, targetPlayer = true, statusAmount = 3, mode = AStatusMode.Set}
			],
			_ => [
				new AMove() {isRandom = true, dir = 2, targetPlayer = true},
				new AStatus(){status = ModEntry.Instance.HoverStatus.Status, targetPlayer = true, statusAmount = 2, mode = AStatusMode.Set}
			]
		};
}
