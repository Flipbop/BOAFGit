using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;

namespace Flipbop.BOAF;

internal class Core : Asteroid
{
	public static void ApplyPatches(IHarmony harmony, ILogger logger)
	{
		ModEntry.Instance.Harmony.Patch(
			original: AccessTools.DeclaredMethod(typeof(Combat), nameof(Combat.BeginCardAction)),
			postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(Core_Distance_Destroy))
		);
	}

	public static void Core_Distance_Destroy(G g, Combat __instance)
	{
		foreach (KeyValuePair<int, StuffBase> core in __instance.stuff)
		{
			if (core.Value is Core)
			{
				int distanceAllowed = 1;
				if (g.state.EnumerateAllArtifacts().Any((a) => a is DebrisNetArtifact))
				{
					distanceAllowed++;
				}
				
				if (core.Key <= g.state.ship.x - 1 - distanceAllowed || core.Key >= g.state.ship.x + g.state.ship.parts.Count + distanceAllowed ) 
				{
					__instance.cardActions.Add(new AKillThisDrone() {droneX = core.Key, fromPlayer = false});
				}
				
			}
		}
	}
	
	public override bool Invincible()
	{
		return true;
	}

	public override List<CardAction>? GetActionsOnShotWhileInvincible(State s, Combat c, bool wasPlayer, int damage)
	{
		List<CardAction> actions = new List<CardAction>();
		
		actions.Add(new ASingleCoreMove() {droneX = x, fromPlayer = wasPlayer});
		
		return actions;
	}

	public override List<CardAction>? GetActionsOnBonkedWhileInvincible(State s, Combat c, bool wasPlayer, StuffBase thing)
	{
		List<CardAction> actions = new List<CardAction>();
		
		actions.Add(new ASingleCoreMove() {droneX = x, fromPlayer = wasPlayer});
		
		return actions;	}
}

internal class DemonCore : Core, IRegisterable
{
	private static ISpriteEntry DemonCoreSprite = null!;
	private static ISpriteEntry DemonCoreIcon = null!;

	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		DemonCoreSprite = ModEntry.Instance.DemonCoreSprite;
		DemonCoreIcon = ModEntry.Instance.DemonCoreIcon;
	}

	public override void Render(G g, Vec v)
		=> DrawWithHilight(g, DemonCoreSprite.Sprite, v + GetOffset(g), flipY: targetPlayer);

	public override Spr? GetIcon()
		=> DemonCoreIcon.Sprite;

	public override List<Tooltip> GetTooltips()
		=> [
			new GlossaryTooltip($"midrow.{ModEntry.Instance.Package.Manifest.UniqueName}::DemonCore")
			{
				Icon = DemonCoreIcon.Sprite,
				TitleColor = Colors.midrow,
				Title = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "DemonCore", "name"]),
				Description = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "DemonCore", "description"]),
			},
			.. (bubbleShield ? [new TTGlossary("midrow.bubbleShield")] : Array.Empty<Tooltip>())
		];

	public override List<CardAction> GetActions(State s, Combat c)
	{
		List<CardAction> actions = new List<CardAction>();
		if (s.EnumerateAllArtifacts().Any((a) => a is DemonHeartArtifact))
		{
			actions.Add(new AAttack() {fromDroneX = x, damage = 1, targetPlayer = targetPlayer});
		}
		
		return actions;
	}
}


internal class AquaCore : Core, IRegisterable
{
	private static ISpriteEntry AquaCoreSprite = null!;
	private static ISpriteEntry AquaCoreIcon = null!;

	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		AquaCoreSprite = ModEntry.Instance.AquaCoreSprite;
		AquaCoreIcon = ModEntry.Instance.AquaCoreIcon;
	}

	public override void Render(G g, Vec v)
		=> DrawWithHilight(g, AquaCoreSprite.Sprite, v + GetOffset(g), flipY: targetPlayer);

	public override Spr? GetIcon()
		=> AquaCoreIcon.Sprite;

	public override List<Tooltip> GetTooltips()
		=> [
			new GlossaryTooltip($"midrow.{ModEntry.Instance.Package.Manifest.UniqueName}::AquaCore")
			{
				Icon = AquaCoreIcon.Sprite,
				TitleColor = Colors.midrow,
				Title = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "AquaCore", "name"]),
				Description = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "AquaCore", "description"]),
			},
			.. (bubbleShield ? [new TTGlossary("midrow.bubbleShield")] : Array.Empty<Tooltip>())
		];

	public override List<CardAction> GetActions(State s, Combat c)
	{
		List<CardAction> actions = new List<CardAction>();
		if (s.EnumerateAllArtifacts().Any((a) => a is AquaHeartArtifact))
		{
			actions.Add(new AAttack {fromDroneX = x, isBeam = true, targetPlayer = !targetPlayer, status = Status.tempShield, statusAmount = 2 });
		}
		
		return actions;
	}
}

internal class StoneCore : Core, IRegisterable
{
	private static ISpriteEntry StoneCoreSprite = null!;
	private static ISpriteEntry StoneCoreIcon = null!;

	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		StoneCoreSprite = ModEntry.Instance.StoneCoreSprite;
		StoneCoreIcon = ModEntry.Instance.StoneCoreIcon;
	}

	public override void Render(G g, Vec v)
		=> DrawWithHilight(g, StoneCoreSprite.Sprite, v + GetOffset(g), flipY: targetPlayer);

	public override Spr? GetIcon()
		=> StoneCoreIcon.Sprite;

	public override List<Tooltip> GetTooltips()
		=> [
			new GlossaryTooltip($"midrow.{ModEntry.Instance.Package.Manifest.UniqueName}::StoneCore")
			{
				Icon = StoneCoreIcon.Sprite,
				TitleColor = Colors.midrow,
				Title = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "StoneCore", "name"]),
				Description = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "StoneCore", "description"]),
			},
			.. (bubbleShield ? [new TTGlossary("midrow.bubbleShield")] : Array.Empty<Tooltip>())
		];

	public override List<CardAction> GetActions(State s, Combat c)
	{
		List<CardAction> actions = new List<CardAction>();
		if (s.EnumerateAllArtifacts().Any((a) => a is StoneHeartArtifact))
		{
			actions.Add(new AAttack {fromDroneX = x, isBeam = true, targetPlayer = !targetPlayer, status = Status.shield, statusAmount = 1 });
		}
		
		return actions;
	}
}

internal sealed class LavaCore : Core, IRegisterable
{
	private static ISpriteEntry LavaCoreSprite = null!;
	private static ISpriteEntry LavaCoreIcon = null!;

	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		LavaCoreSprite = ModEntry.Instance.LavaCoreSprite;
		LavaCoreIcon = ModEntry.Instance.LavaCoreIcon;
	}

	public override void Render(G g, Vec v)
		=> DrawWithHilight(g, LavaCoreSprite.Sprite, v + GetOffset(g), flipY: targetPlayer);

	public override Spr? GetIcon()
		=> LavaCoreIcon.Sprite;

	public override List<Tooltip> GetTooltips()
		=> [
			new GlossaryTooltip($"midrow.{ModEntry.Instance.Package.Manifest.UniqueName}::LavaCore")
			{
				Icon = LavaCoreIcon.Sprite,
				TitleColor = Colors.midrow,
				Title = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "LavaCore", "name"]),
				Description = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "LavaCore", "description"]),
			},
			.. (bubbleShield ? [new TTGlossary("midrow.bubbleShield")] : Array.Empty<Tooltip>())
		];

	public override List<CardAction> GetActions(State s, Combat c)
	{
		List<CardAction> actions = new List<CardAction>();
		if (s.EnumerateAllArtifacts().Any((a) => a is AquaHeartArtifact))
		{
			actions.Add(new AAttack {fromDroneX = x, isBeam = true, targetPlayer = !targetPlayer, status = Status.tempShield, statusAmount = 2 });
		}
		if (s.EnumerateAllArtifacts().Any((a) => a is DemonHeartArtifact))
		{
			actions.Add(new AAttack() {fromDroneX = x, damage = 1, targetPlayer = targetPlayer});
		}
		
		return actions;
	}
}

internal sealed class BrimstoneCore : Core, IRegisterable
{
	private static ISpriteEntry BrimstoneCoreSprite = null!;
	private static ISpriteEntry BrimstoneCoreIcon = null!;

	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		BrimstoneCoreSprite = ModEntry.Instance.BrimstoneCoreSprite;
		BrimstoneCoreIcon = ModEntry.Instance.BrimstoneCoreIcon;
	}

	public override void Render(G g, Vec v)
		=> DrawWithHilight(g, BrimstoneCoreSprite.Sprite, v + GetOffset(g), flipY: targetPlayer);

	public override Spr? GetIcon()
		=> BrimstoneCoreIcon.Sprite;

	public override List<Tooltip> GetTooltips()
		=> [
			new GlossaryTooltip($"midrow.{ModEntry.Instance.Package.Manifest.UniqueName}::BrimstoneCore")
			{
				Icon = BrimstoneCoreIcon.Sprite,
				TitleColor = Colors.midrow,
				Title = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "BrimstoneCore", "name"]),
				Description = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "BrimstoneCore", "description"]),
			},
			.. (bubbleShield ? [new TTGlossary("midrow.bubbleShield")] : Array.Empty<Tooltip>())
		];

	public override List<CardAction> GetActions(State s, Combat c)
	{
		List<CardAction> actions = new List<CardAction>();
		if (s.EnumerateAllArtifacts().Any((a) => a is StoneHeartArtifact))
		{
			actions.Add(new AAttack {fromDroneX = x, isBeam = true, targetPlayer = !targetPlayer, status = Status.shield, statusAmount = 1 });
		}
		if (s.EnumerateAllArtifacts().Any((a) => a is DemonHeartArtifact))
		{
			actions.Add(new AAttack() {fromDroneX = x, damage = 1, targetPlayer = targetPlayer});
		}
		
		return actions;
	}
}

internal sealed class MossCore : Core, IRegisterable
{
	private static ISpriteEntry MossCoreSprite = null!;
	private static ISpriteEntry MossCoreIcon = null!;

	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		MossCoreSprite = ModEntry.Instance.MossCoreSprite;
		MossCoreIcon = ModEntry.Instance.MossCoreIcon;
	}

	public override void Render(G g, Vec v)
		=> DrawWithHilight(g, MossCoreSprite.Sprite, v + GetOffset(g), flipY: targetPlayer);

	public override Spr? GetIcon()
		=> MossCoreIcon.Sprite;

	public override List<Tooltip> GetTooltips()
		=> [
			new GlossaryTooltip($"midrow.{ModEntry.Instance.Package.Manifest.UniqueName}::MossCore")
			{
				Icon = MossCoreIcon.Sprite,
				TitleColor = Colors.midrow,
				Title = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "MossCore", "name"]),
				Description = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "MossCore", "description"]),
			},
			.. (bubbleShield ? [new TTGlossary("midrow.bubbleShield")] : Array.Empty<Tooltip>())
		];

	public override List<CardAction> GetActions(State s, Combat c)
	{
		List<CardAction> actions = new List<CardAction>();
		if (s.EnumerateAllArtifacts().Any((a) => a is StoneHeartArtifact))
		{
			actions.Add(new AAttack {fromDroneX = x, isBeam = true, targetPlayer = !targetPlayer, status = Status.shield, statusAmount = 1 });
		}
		if (s.EnumerateAllArtifacts().Any((a) => a is AquaHeartArtifact))
		{
			actions.Add(new AAttack {fromDroneX = x, isBeam = true, targetPlayer = !targetPlayer, status = Status.tempShield, statusAmount = 2 });
		}
		return actions;
	}
}

internal sealed class InfinityCore : Core, IRegisterable
{
	private static ISpriteEntry InfinityCoreSprite = null!;
	private static ISpriteEntry InfinityCoreIcon = null!;

	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		InfinityCoreSprite = ModEntry.Instance.InfinityCoreSprite;
		InfinityCoreIcon = ModEntry.Instance.InfinityCoreIcon;
	}

	public override void Render(G g, Vec v)
		=> DrawWithHilight(g, InfinityCoreSprite.Sprite, v + GetOffset(g), flipY: targetPlayer);

	public override Spr? GetIcon()
		=> InfinityCoreIcon.Sprite;

	public override List<Tooltip> GetTooltips()
		=> [
			new GlossaryTooltip($"midrow.{ModEntry.Instance.Package.Manifest.UniqueName}::InfinityCore")
			{
				Icon = InfinityCoreIcon.Sprite,
				TitleColor = Colors.midrow,
				Title = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "InfinityCore", "name"]),
				Description = ModEntry.Instance.Localizations.Localize(["Centi","midrow", "InfinityCore", "description"]),
			},
			.. (bubbleShield ? [new TTGlossary("midrow.bubbleShield")] : Array.Empty<Tooltip>())
		];

	public override List<CardAction> GetActions(State s, Combat c)
	{
		List<CardAction> actions = new List<CardAction>();
		if (s.EnumerateAllArtifacts().Any((a) => a is StoneHeartArtifact))
		{
			actions.Add(new AAttack {fromDroneX = x, isBeam = true, targetPlayer = !targetPlayer, status = Status.shield, statusAmount = 1 });
		}
		if (s.EnumerateAllArtifacts().Any((a) => a is AquaHeartArtifact))
		{
			actions.Add(new AAttack {fromDroneX = x, isBeam = true, targetPlayer = !targetPlayer, status = Status.tempShield, statusAmount = 2 });
		}
		if (s.EnumerateAllArtifacts().Any((a) => a is DemonHeartArtifact))
		{
			actions.Add(new AAttack() {fromDroneX = x, damage = 1, targetPlayer = targetPlayer});
		}
		return actions;
	}
}

public sealed class ASingleCoreMove : CardAction
{
	public required int droneX;
	public bool fromPlayer = false; 
  
	public override void Begin(G g, State s, Combat c)
	{
		List<int> coresMoved = new List<int>();

		if (!fromPlayer)
		{
			int x = droneX;
			while (c.stuff.GetValueOrDefault(x) is Core)
			{
				coresMoved.Add(x);
				x++;
			}
		}
		else
		{
			int x = droneX;
			while (c.stuff.GetValueOrDefault(x) is Core)
			{
				coresMoved.Add(x);
				x--;
			}
		}

		coresMoved.Reverse();
		foreach (int xValue in coresMoved)
		{
			ADroneMove.DoMoveSingleDrone(s, c, xValue, fromPlayer? -1 : 1, fromPlayer);
		}
		
	}
}

