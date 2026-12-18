using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;

namespace Flipbop.BOAF;

internal sealed class JoystickDriftCard : Card, IRegisterable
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
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/JumpTheLine.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva", "card", "JoystickDrift", "name"]).Localize
		});
	}

	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = 1,
			flippable = true,
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			Upgrade.A => [
				new AMove() {dir = 1, targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 2, targetPlayer = true},
				new AAttack() {damage = GetDmg(s, 1)},
			],
			Upgrade.B => [
				new AMove() {dir = 2, targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 1, targetPlayer = true},
				new AAttack() {damage = GetDmg(s, 1)},
			],
			_ => [
				new AMove() {dir = 1, targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 1, targetPlayer = true},
				new AAttack() {damage = GetDmg(s, 1)},

			]
		};
}
