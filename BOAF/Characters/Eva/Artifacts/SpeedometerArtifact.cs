using System;
using HarmonyLib;
using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Shockah.Kokoro;

namespace Flipbop.BOAF;

internal sealed class SpeedometerArtifact : Artifact, IRegisterable
{
	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		helper.Content.Artifacts.RegisterArtifact("Speedometer", new()
		{
			ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
			Meta = new()
			{
				owner = ModEntry.Instance.EvaDeck.Deck,
				pools = ModEntry.GetArtifactPools(MethodBase.GetCurrentMethod()!.DeclaringType!)
			},
			Sprite = helper.Content.Sprites
				.RegisterSprite(ModEntry.Instance.Package.PackageRoot.GetRelativeFile("assets/Eva/Artifacts/Speedometer.png"))
				.Sprite,
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Eva", "artifact", "Speedometer", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["Eva", "artifact", "Speedometer", "description"])
				.Localize
		});
		
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(ACardSelect), nameof(ACardSelect.BeginWithRoute)),
			postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(ACardSelect_BeginWithRoute_Postfix))
		);
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(CardBrowse), nameof(CardBrowse.GetCardList)),
			postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(CardBrowse_GetCardList_Postfix))
		);
	}

	public override void OnReceiveArtifact(State state)
	{
		base.OnReceiveArtifact(state);
		state.GetCurrentQueue().QueueImmediate( new ACardSelect()
		{
			browseAction = new CardSelectAddMomentum(),
			browseSource = CardBrowse.Source.Deck,
			filterTemporary = false,
			FilterEffects = true,
			allowCancel = false
		});
	}
	
	private static void ACardSelect_BeginWithRoute_Postfix(ACardSelect __instance, ref Route? __result)
	{
		if (__result is not CardBrowse route)
			return;
		route.FilterEffects = __instance.FilterEffects;
	}

	private static void CardBrowse_GetCardList_Postfix(G g, CardBrowse __instance, ref List<Card> __result)
	{
		if (__instance.FilterEffects is not true)
			return;
		
		for (var i = __result.Count - 1; i >= 0; i--)
			if (__result[i].GetHasMomentum())
				__result.RemoveAt(i);
		for (var i = __result.Count - 1; i >= 0; i--)
		{
			bool hasStatus = false;
			for (var b = __result[i].GetActions(g.state, (Combat)g.state.route).Count - 1; b >= 0; b--)
			{
				IEnumerable<CardAction> list = ModEntry.Instance.KokoroApi.WrappedActions.GetWrappedCardActionsRecursively(__result[i].GetActions(g.state, (Combat)g.state.route)[b]);
				foreach (CardAction action in list)
				{
					if (action is AStatus) 
						hasStatus = true;
				}
			}

			if (!hasStatus)
			{
				__result.RemoveAt(i);
			}
		}
	}
}

file static class SpeedometerExt
{
	extension(ACardSelect action)
	{
		public bool? FilterEffects
		{
			get => ModEntry.Instance.Helper.ModData.GetOptionalModData<bool>(action, "FilterEffects");
			set => ModEntry.Instance.Helper.ModData.SetOptionalModData(action, "FilterEffects", value);
		}
	}
	
	extension(CardBrowse route)
	{
		public bool? FilterEffects
		{
			get => ModEntry.Instance.Helper.ModData.GetOptionalModData<bool>(route, "FilterEffects");
			set => ModEntry.Instance.Helper.ModData.SetOptionalModData(route, "FilterEffects", value);
		}
	}
}

public class CardSelectAddMomentum : CardAction
{
	public override Route? BeginWithRoute(G g, State s, Combat c)
	{
		if (selectedCard != null)
		{
			ModEntry.Instance.helper.Content.Cards.SetCardTraitOverride(s, selectedCard, ModEntry.Instance.MomentumTrait, true, true);
			ModEntry.Instance.helper.Content.Cards.SetCardTraitOverride(s, selectedCard, ModEntry.Instance.helper.Content.Cards.ExhaustCardTrait, true, true);
			selectedCard.SetHasMomentum(true);

			return new CustomShowCards
			{
				messageKey = $"{ModEntry.Instance.Package.Manifest.UniqueName}::{nameof(SpeedometerArtifact)}::ShowCards",
				Message = ModEntry.Instance.Localizations.Localize(["Eva","artifact", "Speedometer", "ui"]),
				cardIds = [selectedCard.uuid]
			};
		}
		return null;
	}

	public override string? GetCardSelectText(State s)
	{
		return "Select a card to add <c=cardtrait>momentum and exhaust</c> to.";
	}
	
	private sealed class CustomShowCards : ShowCards
	{
		public required string Message;

		public override void Render(G g)
		{
			DB.currentLocale.strings[messageKey] = Message;
			base.Render(g);
		}
	}
}