using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;

namespace Flipbop.BOAF;

internal sealed class AutopilotCard : Card, IRegisterable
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
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/Optimize.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","card", "Autopilot", "name"]).Localize
		});
	}

	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = 0,
			retain = upgrade == Upgrade.B,
			recycle = upgrade == Upgrade.B,
			description =
			ModEntry.Instance.Localizations.Localize([
			"Eva", "card", "Autopilot", "description", upgrade.ToString()
				]),
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			_=>[
				new ToolTipHover()
			]
		};

	public override void OnDraw(State s, Combat c)
	{
		if (upgrade == Upgrade.None || upgrade == Upgrade.B)
		{
			c.Queue(new AStatus() {status = ModEntry.Instance.HoverStatus.Status, statusAmount = 1, mode = AStatusMode.Set, targetPlayer = true});
		} else if (upgrade == Upgrade.A)
		{
			c.Queue(new AStatus() {status = ModEntry.Instance.HoverStatus.Status, statusAmount = 2, mode = AStatusMode.Set, targetPlayer = true});
		}
	}
}

public class ToolTipHover : CardAction
{
	public override List<Tooltip> GetTooltips(State s)
	{
		return [
			new GlossaryTooltip($"action.{ModEntry.Instance.Package.Manifest.UniqueName}::HoverTooltip")
			{
				Description = ModEntry.Instance.Localizations.Localize(["Eva","status", "Hover", "description"]),
				Title = ModEntry.Instance.Localizations.Localize(["Eva","status", "Hover", "name"]),
				Icon = ModEntry.Instance.hoverSprite.Sprite,
				TitleColor = Colors.status
			}
		];
	}
}
