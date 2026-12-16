using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class NextGearCard : Card, IRegisterable, IHasCustomCardTraits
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
			Art = StableSpr.cards_colorless,//helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Cards/EscapePlan.png")).Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","card", "NextGear", "name"]).Localize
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
			cost = 2,
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			Upgrade.A => [
				new AStatus() {status = Status.evade, statusAmount = 3, targetPlayer = true, mode = AStatusMode.Set},
				new AStatus() {status = Status.loseEvadeNextTurn, statusAmount = 1, targetPlayer = true},
			],
			Upgrade.B => [
				new AStatus() {status = Status.evade, statusAmount = 2, targetPlayer = true},
				new AStatus() {status = Status.loseEvadeNextTurn, statusAmount = 1, targetPlayer = true},
			],
			_=> [
				new AStatus() {status = Status.evade, statusAmount = 2, targetPlayer = true, mode = AStatusMode.Set},
				new AStatus() {status = Status.loseEvadeNextTurn, statusAmount = 1, targetPlayer = true},
			]
		};
}
