using FSPRO;
using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class IncreaseThrustersCard : Card, IRegisterable, IHasCustomCardTraits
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
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva","card", "IncreaseThrusters", "name"]).Localize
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
			cost = 1,
		};

	public override List<CardAction> GetActions(State s, Combat c)
		=> upgrade switch
		{
			Upgrade.B => [
				new AStatus() {status = ModEntry.Instance.HoverStatus.Status, statusAmount = -2, targetPlayer = true},
				new AMove() {isRandom = true, dir = 1, targetPlayer = true},
				new AMove() {isRandom = true, dir = 1, targetPlayer = true}
			],
			Upgrade.A => [
				new AStatus() {status = ModEntry.Instance.HoverStatus.Status, statusAmount = -2, targetPlayer = true, mode = AStatusMode.Set},
				new AMove() {isRandom = true, dir = 2, targetPlayer = true},
			],
			_ => [
				new AStatus() {status = ModEntry.Instance.HoverStatus.Status, statusAmount = -2, targetPlayer = true, mode = AStatusMode.Set},
				new AMove() {isRandom = true, dir = 1, targetPlayer = true},
				new AMove() {isRandom = true, dir = 1, targetPlayer = true}

			]
		};
}