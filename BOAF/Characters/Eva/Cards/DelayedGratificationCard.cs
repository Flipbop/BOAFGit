using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class DelayedGratificationCard : Card, IRegisterable, IHasCustomCardTraits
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
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/ReadTheContract.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","card", "DelayedGratification", "name"]).Localize
		});
	}
	public IReadOnlySet<ICardTraitEntry> GetInnateTraits(State state)
	{
		this.SetIsCoreDependent(true);
		HashSet<ICardTraitEntry> cardTraitEntries = new HashSet<ICardTraitEntry>()
		{
			ModEntry.Instance.MomentumTrait
		};
		return cardTraitEntries;
	}
	public override CardData GetData(State state)
		=> new()
		{
			artTint = "FFFFFF",
			cost = upgrade == Upgrade.B? 1 : 2,
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			Upgrade.A => [
				new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 1, targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 1, targetPlayer = true},
			],
			Upgrade.B => [
				new AStatus() {status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 1, targetPlayer = true},
			],
			_ => [
				new AStatus() {status = ModEntry.Instance.AfterburnerStatus.Status, statusAmount = 0, targetPlayer = true},
				new AStatus() {status = ModEntry.Instance.TempAfterburnerStatus.Status, statusAmount = 1, targetPlayer = true},

			]
		};
}
