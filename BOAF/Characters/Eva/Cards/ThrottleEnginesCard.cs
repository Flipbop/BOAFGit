using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;

namespace Flipbop.BOAF;

internal sealed class ThrottleEnginesCard : Card, IRegisterable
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
			Art = StableSpr.cards_colorless,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva", "card", "ThrottleEngines", "name"]).Localize
		});
	}

	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = 2,
			flippable = upgrade != Upgrade.B
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			Upgrade.B => [
				new AAfterburnerHint() {secondStatus = Status.evade, hand = true},
				new AMove() {dir = -1 * (s.ship.Get(ModEntry.Instance.AfterburnerStatus.Status) + s.ship.Get(Status.evade)), targetPlayer = true, isRandom = true},
				new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 0, targetPlayer = true, mode = AStatusMode.Set},
				new AStatus() {status = Status.evade, statusAmount = 0, targetPlayer = true, mode = AStatusMode.Set},
			],
			Upgrade.A => [
				new AAfterburnerHint() {hand = true},
				new AMove() {dir = -1 * s.ship.Get(ModEntry.Instance.AfterburnerStatus.Status), targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 1, targetPlayer = true, mode = AStatusMode.Set}
			],
			_ => [
				new AAfterburnerHint() {hand = true},
				new AMove() {dir = -1 * s.ship.Get(ModEntry.Instance.AfterburnerStatus.Status), targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 0, targetPlayer = true, mode = AStatusMode.Set}
			]
		};
	
	public sealed class AAfterburnerHint : AVariableHint
	{
		public override Icon? GetIcon(State s)
			=> new(ModEntry.Instance.afterburnerSprite.Sprite, null, Colors.textMain);


		public override List<Tooltip> GetTooltips(State s)
		{
			List<GlossaryTooltip> tooltips = new List<GlossaryTooltip>();
			if (secondStatus == Status.evade)
			{
				tooltips.Add(new GlossaryTooltip($"action.{ModEntry.Instance.Package.Manifest.UniqueName}::AfterburnerEvadeX")
				{
					Description = ModEntry.Instance.Localizations.Localize(["Eva","action", "CurrentAfterburnerEvade", "description"])
				});
			}
			else
			{
				tooltips.Add(new GlossaryTooltip($"action.{ModEntry.Instance.Package.Manifest.UniqueName}::AfterburnerX")
				{
					Description = ModEntry.Instance.Localizations.Localize(["Eva","action", "CurrentAfterburner", "description"])
				});
			}

			return new List<Tooltip>(tooltips);
		}
	}
}
