using HarmonyLib;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using Nickel.Common;
using Shockah.Kokoro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Flipbop.BOAF;

public sealed class ModEntry : SimpleMod
{
	internal static ModEntry Instance { get; private set; } = null!;
	internal readonly IBOAFApi Api = new ApiImplementation();

	internal IHarmony Harmony { get; }
	internal IKokoroApi.IV2 KokoroApi { get; }
	internal IDuoArtifactsApi? DuoArtifactsApi { get; }
	public LocalDB localDB { get; set; } = null!;
	internal ILocalizationProvider<IReadOnlyList<string>> AnyLocalizations { get; }
	internal ILocaleBoundNonNullLocalizationProvider<IReadOnlyList<string>> Localizations { get; }
	internal List<IModSettingsApi.IModSetting> SettingsEntries = [];

	internal ModSettings ModSettings = new();

	
	#region Cull
	internal IDeckEntry CullDeck { get; }
	internal IPlayableCharacterEntryV2 CullCharacter { get; }
	internal IStatusEntry SoulEnergyStatus { get; }
	internal IStatusEntry FearStatus { get; }
	internal IStatusEntry SoulDrainStatus { get; }
	internal IStatusEntry EmpoweredStatus { get; }
	internal IStatusEntry CloakedStatus { get; }
	internal ISpriteEntry CullFullBody { get; set; }
	internal ISpriteEntry FemCullFullBody { get; set; }
	internal ISpriteEntry harvestAttackSprite { get; }
	internal ISpriteEntry soulEnergySprite { get; }
	internal ISpriteEntry soulDrainSprite { get; }
	internal ISpriteEntry fearSprite { get; }
	internal ISpriteEntry empoweredSprite { get; }
	internal ISpriteEntry cloakedSprite { get; }
	internal Spr UncommonCullBorder { get; }
	internal Spr RareCullBorder { get; }
	internal List<Spr> cullNeutralAnim { get; }
	internal List<Spr> femCullNeutralAnim { get; }
	internal List<Spr> cullGlowAnim { get; }
	internal List<Spr> femCullGlowAnim { get; }
	internal List<Spr> femCullMini { get; }
	internal ISpriteEntry WispSprite { get; }
	internal ISpriteEntry WispIcon { get; }
	internal ISpriteEntry DormantWispIcon { get; }
	internal ISpriteEntry DormantWispSprite { get; }
	internal ISpriteEntry GreaterWispSprite { get; }
	internal ISpriteEntry GreaterWispIcon { get; }
	internal ISpriteEntry DormantGreaterWispIcon { get; }
	internal ISpriteEntry DormantGreaterWispSprite { get; }
	
	internal enum CharacterVariant
	{
		Default,
		FemVariant
	}

	internal CharacterVariant currCharVariant;
	#endregion
	#region Jay
	internal IDeckEntry JayDeck { get; }
	internal IPlayableCharacterEntryV2 JayCharacter { get; }
	internal ISpriteEntry JayFullBody { get; set; }
	internal ISpriteEntry reconfigureSprite { get; }
	internal ISpriteEntry rebuildCannonSprite { get; }
	internal ISpriteEntry rebuildCockpitSprite { get; }
	internal ISpriteEntry rebuildWingSprite { get; }
	internal ISpriteEntry rebuildBaySprite { get; }
	internal ISpriteEntry rebuildScaffoldSprite { get; }
	internal ISpriteEntry rebuildCommsSprite { get; }
	internal ISpriteEntry rebuildSprite { get; }


	internal ISpriteEntry detectSprite { get; }
	internal IStatusEntry SignalBoosterStatus { get; }
	internal IStatusEntry LessEnergyAllTurnsStatus { get; }
	internal ISpriteEntry signalBoosterSprite { get; }
	internal ISpriteEntry lessEnergyAllTurnsSprite { get; }
	internal string rebuiltCannonSprite { get; }
	internal string rebuiltCockpitSprite { get; }
	internal string rebuiltBaySprite { get; }
	internal string rebuiltScaffoldSprite { get; }
	internal string rebuiltWingSprite { get; }
	internal string rebuiltCommsSprite { get; }
	
	internal INonPlayableCharacterEntryV2 ValvCharacter { get; }
	
	#endregion
	#region Luna
	internal IDeckEntry LunaDeck { get; }
	internal IPlayableCharacterEntryV2 LunaCharacter { get; }
	internal ISpriteEntry LunaFullBody { get; set; }
	internal IStatusEntry StardustStatus { get; }
	internal IStatusEntry ResidualDustStatus { get; }
	internal ISpriteEntry stardustSprite { get; }
	internal ISpriteEntry residualDustSprite { get; }
	internal ISpriteEntry stardustCostSprite { get; }
	internal ICardTraitEntry ShimmeredTrait { get; }
	internal ISpriteEntry ShimmeredIcon { get; }
	internal INonPlayableCharacterEntryV2 KassCharacter { get; }
	#endregion
	#region Centi
	internal IDeckEntry CentiDeck { get; }
	internal IPlayableCharacterEntryV2 CentiCharacter { get; }
	internal ISpriteEntry CentiFullBody { get; set; }
	internal Spr UncommonCentiBorder { get; }
	internal Spr RareCentiBorder { get; }
	internal IStatusEntry NanomachinesStatus { get; }
	internal ISpriteEntry nanomachinesSprite { get; }
	internal IStatusEntry BubbleSiphonStatus { get; }
	internal ISpriteEntry bubbleSiphonSprite { get; }
	internal ISpriteEntry DemonCoreSprite { get; }
	internal ISpriteEntry DemonCoreIcon { get; }
	internal ISpriteEntry DemonCoreEmptyIcon { get; }

	internal ISpriteEntry AquaCoreSprite { get; }
	internal ISpriteEntry AquaCoreIcon { get; }
	internal ISpriteEntry AquaCoreEmptyIcon { get; }

	internal ISpriteEntry StoneCoreSprite { get; }
	internal ISpriteEntry StoneCoreIcon { get; }
	internal ISpriteEntry StoneCoreEmptyIcon { get; }

	internal ISpriteEntry LavaCoreSprite { get; }
	internal ISpriteEntry LavaCoreIcon { get; }
	internal ISpriteEntry BrimstoneCoreSprite { get; }
	internal ISpriteEntry BrimstoneCoreIcon { get; }
	internal ISpriteEntry MossCoreSprite { get; }
	internal ISpriteEntry MossCoreIcon { get; }
	internal ISpriteEntry InfinityCoreSprite { get; }
	internal ISpriteEntry InfinityCoreIcon { get; }
	internal ISpriteEntry TempShieldDroneSprite { get; }
	internal ISpriteEntry TempShieldDroneIcon { get; }
	internal ICardTraitEntry CoreDependentTrait { get; }
	internal ISpriteEntry CoreDependentIcon { get; }
	internal INonPlayableCharacterEntryV2 GuardCharacter { get; }
	internal INonPlayableCharacterEntryV2 LivingCentiCharacter { get; }

	#endregion
	#region Eva
	internal IDeckEntry EvaDeck { get; }
	internal IPlayableCharacterEntryV2 EvaCharacter { get; }
	internal ISpriteEntry EvaFullBody { get; set; }
	internal IStatusEntry HoverStatus { get; }
	internal IStatusEntry AfterburnerStatus { get; }
	internal IStatusEntry HotshotStatus { get; }
	internal IStatusEntry TempAfterburnerStatus { get; }
	internal ISpriteEntry hoverSprite { get; }
	internal ISpriteEntry afterburnerSprite { get; }
	internal ISpriteEntry hotshotSprite { get; }
	internal ISpriteEntry tempAfterburnerSprite { get; }
	internal ICardTraitEntry MomentumTrait { get; }
	internal ISpriteEntry MomentumIcon { get; }


	#endregion
	
	#region Ships
	internal IShipEntry ThanatosShip { get; }
	internal string thanatosCannonSprite { get; }
	internal string thanatosCannonSuperSprite { get; }
	internal string thanatosCockpitSprite { get; }
	internal string thanatosBaySprite { get; }
	internal string thanatosWingSprite { get; }
	internal ISpriteEntry thanatosChassisSprite { get; }
	internal IShipEntry VulcanShip { get; }
	internal string vulcanCannonSprite { get; }
	internal string vulcanCockpitSprite { get; }
	internal string vulcanBaySprite { get; }
	internal string vulcanLeftWingSprite { get; }
	internal string vulcanMidWingSprite { get; }
	internal string vulcanRightWingSprite { get; }
	internal ISpriteEntry vulcanChassisSprite { get; }
	internal IShipEntry AthenaShip { get; }
	internal string athenaCannonSprite { get; }
	internal string athenaCockpitSprite { get; }
	internal string athenaBaySprite { get; }
	internal string athenaWingSprite { get; }
	internal ISpriteEntry athenaChassisSprite { get; }

	internal IShipEntry NeptuneShip { get; }
	internal string neptuneCannonSprite { get; }
	internal string neptuneCockpitSprite { get; }
	internal string neptuneBaySprite { get; }
	internal string neptuneCommsSprite { get; }
	internal ISpriteEntry neptuneChassisSprite { get; }
	
	internal IShipEntry HermesShip { get; }
	internal string hermesCannonSprite { get; }
	internal string hermesCockpitSprite { get; }
	internal string hermesBaySprite { get; }
	internal string hermesWingSprite { get; }
	internal string hermesScaffoldSprite { get; }
	internal ISpriteEntry hermesChassisSprite { get; }
	#endregion
	public ISpriteEntry BGJayWorkshopSprite { get; }
	public ISpriteEntry BGJayWorkshopExplodedSprite { get; }
	public ISpriteEntry BGLunaVillageSprite { get; }
	public ISpriteEntry BGLunaVillageFireSprite { get; }
	public ISpriteEntry BGLunaAcademySprite { get; }
	public ISpriteEntry BGCentiSpaceSprite { get; }
	
	public ISpriteEntry AfterburnerButton { get; }
	public ISpriteEntry AfterburnerButtonOn { get; }

	public IModHelper helper { get; }
	
	
	internal static IReadOnlyList<Type> CommonCardTypes { get; } = [
		typeof(QuickCastCard),
		typeof(HarvestCard),
		typeof(WillOWispCard),
		typeof(DashAttackCard),
		typeof(StunningStrikeCard),
		typeof(NecromancyCard),
		typeof(ExcessiveForceCard),
		typeof(RealignCard),
		typeof(FlightyCard),
		
		typeof(ReorganizeCard),
		typeof(SensoryShotCard),
		typeof(AmplifierCard),
		typeof(ReadTheContractCard),
		typeof(CommandCenterCard),
		typeof(CommsHubCard),
		typeof(ControlZCard),
		typeof(JumpTheLineCard),
		typeof(ShiftCard),
		
		typeof(ShinyShotCard),
		typeof(StarryShieldCard),
		typeof(EnergySapCard),
		typeof(PiercingLightCard),
		typeof(OrionsBeltCard),
		typeof(SolarPowerCard),
		typeof(PremeditateCard),
		typeof(ShillelaghCard),
		typeof(BulletWardCard),
		
		typeof(FireAndIceCard),
		typeof(AgressiveDefenseCard),
		typeof(LifeAndDeathCard),
		typeof(StabilityAndChaosCard),
		typeof(CapacitorSlugCard),
		typeof(InstaShieldsCard),
		typeof(DoubleShieldCard),
		typeof(PunishmentCard),
		typeof(GeneratorCard),
		
		typeof(ClickHeelsCard),
		typeof(DashCard),
		typeof(DelayedGratificationCard),
		typeof(EngageCard),
		typeof(IncreaseThrustersCard),
		typeof(InvertControlsCard),
		typeof(JoystickDriftCard),
		typeof(RevEnginesCard),
		typeof(ShimmyCard),
	];

	internal static IReadOnlyList<Type> UncommonCardTypes { get; } = [
		typeof(BargainCard),
		typeof(SummonCard),
		typeof(WispArrayCard),
		typeof(SoulBlastCard),
		typeof(AbsorbCard),
		typeof(RageCard), 
		typeof(NoxoiusCloudCard),
		
		typeof(HeavyArmoringCard),
		typeof(OptimizeCard),
		typeof(EscapePlanCard),
		typeof(LaunchCodesCard),
		typeof(SignalRelayCard),
		typeof(MixItUpCard), 
		typeof(ShootingGalleryCard),
		
		typeof(MoteCard),
		typeof(MoonbeamCard),
		typeof(InstantFreezeCard),
		typeof(BoonCard),
		typeof(CradlesCometCard),
		typeof(GatherCard), 
		typeof(NorthStarCard),
		
		typeof(TidalWaveCard),
		typeof(BackupCoreCard),
		typeof(Lv2CoreCard),
		typeof(HardenCard),
		typeof(BubbleSiphonCard),
		typeof(DemonicConverterCard), 
		typeof(IncreasedPowerCard),
		
		typeof(AlleviateCard),
		typeof(AutopilotCard),
		typeof(DoubleDownCard),
		typeof(DumpFuelCard),
		typeof(NextGearCard),
		typeof(SustainCard), 
		typeof(ThrottleEnginesCard),
	];

	internal static IReadOnlyList<Type> RareCardTypes { get; } = [
		typeof(VanishCard),
		typeof(CripppleCard),
		typeof(ReapCard),
		typeof(UnstableSpiritCard),
		typeof(DeathTouchCard),
		
		typeof(CannonConstructorCard),
		typeof(FactoryResetCard),
		typeof(BareMinimumCard),
		typeof(OveruseCard),
		typeof(SelectiveSensorsCard),
		
		typeof(CometShowCard),
		typeof(InfiniteShineCard),
		typeof(CosmicCollectionCard),
		typeof(NebulaCard),
		typeof(SpaceTimeCard),
		
		typeof(InfinitePotentialCard),
		typeof(AllTogetherCard),
		typeof(LastStandCard),
		typeof(PhysicalTraumaCard),
		typeof(StoneWallCard),
		
		typeof(HotshotCard),
		typeof(LoadCannonsCard),
		typeof(ParkItCard),
		typeof(SpeedIsKeyCard),
		typeof(ChargeUpCard),
	];

	internal static IReadOnlyList<Type> SpecialCardTypes { get; } = [
		typeof(HarmlessSiphonCard),
		
		typeof(InspectionCard),
		
		typeof(Lv2MossCard),
		typeof(Lv2BrimstoneCard),
		typeof(Lv2LavaCard),

		
		typeof(BasicShotDualCard),
		typeof(BasicShieldDualCard),
		typeof(BasicDodgeDualCard),
		typeof(AthenaTacticsCard),
		
		typeof(BasicLaunchCard),
		
		typeof(AngerCard),
		typeof(DepressionCard),
		typeof(DenialCard),
		/*typeof(BargainingCard),
		typeof(AcceptanceCard)*/
	];
	
	internal static IReadOnlyList<Type> EXECardTypes { get; } = [
		typeof(CullExeCard),
		typeof(JayExeCard),
		typeof(LunaExeCard),
		typeof(CentiExeCard),
		typeof(EvaExeCard)
	];

	internal static IEnumerable<Type> AllCardTypes { get; }
		= [..CommonCardTypes, ..UncommonCardTypes, ..RareCardTypes, ..EXECardTypes, ..SpecialCardTypes];

	internal static IReadOnlyList<Type> CommonArtifacts { get; } = [
		typeof(MercifulReaperArtifact),
		typeof(ThreateningAuraArtifact),
		typeof(OverclockedSiphonArtifact),
		typeof(SoulReservesArtifact),
		typeof(EnhancedFocusArtifact),
		
		typeof(CodeInspectionArtifact),
		typeof(FinalTestArtifact),
		typeof(CellTowerArtifact),
		typeof(ReactiveMaterialsArtifact),
		
		typeof(ComponentPouchArtifact),
		typeof(StellarCharmArtifact),
		typeof(LetterOfAcceptanceArtifact),
		typeof(BackupCrystalArtifact),
		typeof(SolarPendantArtifact),
		
		typeof(DemonHeartArtifact),
		typeof(StoneHeartArtifact),
		typeof(AquaHeartArtifact),
		typeof(DebrisNetArtifact),
		typeof(ShieldStorageArtifact),
		
		typeof(PropellerEngineArtifact),
		typeof(DriversLicenseArtifact),
		typeof(PendulumArtifact),
		typeof(ResidualFuelArtifact),
		typeof(PilotsHelmetArtifact)
	];

	internal static IReadOnlyList<Type> BossArtifacts { get; } = [
		typeof(AnimismArtifact),
		typeof(CursedLanternArtifact),
		typeof(EnchantedScytheArtifact), 
		
		typeof(BlueprintsArtifact),
		typeof(EnhancedSensorsArtifact),
		typeof(BeltFeedArtifact),
		
		typeof(ChronomancyArtifact),
		typeof(SpellShaperArtifact),
		
		typeof(CoreCycleArtifact),
		typeof(ShieldSapperArtifact),
		typeof(SystemRelianceArtifact),
		
		typeof(SpeedometerArtifact),
		typeof(WhirlygigArtifact),
		typeof(AdrenalineShotArtifact),
		
		typeof(ReaperCannonsArtifact),
		typeof(KineticReboundArtifact),
		typeof(EndlessPreparationsArtifact),
		typeof(NaniteBubblesArtifact),
		typeof(HyperdriveFuelArtifact)
	];

	internal static IReadOnlyList<Type> DuoArtifacts { get; } = [
/*		typeof(CleoBooksArtifact),
		typeof(CleoCatArtifact),
		typeof(CleoDizzyArtifact),
		typeof(CleoDrakeArtifact),
		typeof(CleoIsaacArtifact),
		typeof(CleoMaxArtifact),
		typeof(CleoPeriArtifact),
		typeof(CleoRiggsArtifact), */
	];

	internal static IReadOnlyList<Type> StarterArtifacts { get; } = [
		typeof(SoulSiphonArtifact),
		typeof(LunarPendantArtifact),
		
		typeof(HunterCannonsArtifact),
		typeof(VulcanPlatingArtifact),
		typeof(BattleTacticsArtifact),
		typeof(BubbleGeneratorArtifact),
		typeof(ErrantControlsArtifact)
	];

	internal static IReadOnlyList<Type> MidrowObjects { get; } = [
		typeof(Wisp),
		typeof(GreaterWisp),
		typeof(DormantWisp),
		typeof(DormantGreaterWisp),
		
		typeof(Comet),
		
		typeof(DemonCore),
		typeof(AquaCore),
		typeof(StoneCore),
		typeof(LavaCore),
		typeof(MossCore),
		typeof(BrimstoneCore),
		typeof(InfinityCore),
		typeof(TempShieldDrone),
		
	];

	internal static IReadOnlyList<Type> EnemyTypes { get; } =
	[
		typeof(AngerEnemy),
		typeof(DepressionEnemy),
		//typeof(BargainingEnemy),
		typeof(DenialEnemy),
		//typeof(AcceptanceEnemy),
		//typeof(DeathEnemy),
	];
	
	internal static IEnumerable<Type> AllArtifactTypes
		=> [..CommonArtifacts, ..BossArtifacts, ..StarterArtifacts];

	internal static readonly IEnumerable<Type> RegisterableTypes
		= [..AllCardTypes, ..AllArtifactTypes, ..MidrowObjects,];

	internal static readonly IEnumerable<Type> LateRegisterableTypes
		= [..DuoArtifacts];

	public ModEntry(IPluginPackage<IModManifest> package, IModHelper helper, ILogger logger) : base(package, helper, logger)
	{
		#region Register Sprites
		
		
		
		harvestAttackSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Icons/HarvestAttack.png"));
		soulEnergySprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Status/SoulEnergy.png"));
		soulDrainSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Status/SoulDrain.png"));
		fearSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Status/Fear.png"));
		empoweredSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Status/Empowered.png"));
		cloakedSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Status/Cloaked.png"));
		cullNeutralAnim = Enumerable.Range(0, 4)
			.Select(i =>
				helper.Content.Sprites
					.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/Neutral/{i}.png"))
					.Sprite)
			.ToList();
		femCullNeutralAnim = Enumerable.Range(0, 4)
			.Select(i =>
				helper.Content.Sprites
					.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/NeutralF/{i}.png"))
					.Sprite)
			.ToList();
		cullGlowAnim = Enumerable.Range(0, 4)
			.Select(i =>
				helper.Content.Sprites
					.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/Glow/{i}.png")).Sprite)
			.ToList();
		femCullGlowAnim = Enumerable.Range(0, 4)
			.Select(i =>
				helper.Content.Sprites
					.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/GlowF/{i}.png")).Sprite)
			.ToList();
		femCullMini = Enumerable.Range(0, 4)
			.Select(i =>
				helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Character/miniF.png"))
					.Sprite)
			.ToList();
		
		currCharVariant = CharacterVariant.Default;

		WispSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Midrow/Wisp.png"));
		WispIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Icons/WispIcon.png"));
		DormantWispIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Icons/DormantWispIcon.png"));
		DormantWispSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Midrow/DormantWisp.png"));
		GreaterWispSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Midrow/GreaterWisp.png"));
		GreaterWispIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Icons/GreaterWispIcon.png"));
		DormantGreaterWispIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Icons/DormantGreaterWispIcon.png"));
		DormantGreaterWispSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Midrow/DormantGreaterWisp.png"));

		reconfigureSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Icons/Reconfigure.png"));
		rebuildSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Icons/Rebuild.png"));
		rebuildCannonSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Icons/RebuildCannon.png"));
		rebuildCockpitSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Icons/RebuildCockpit.png"));
		rebuildCommsSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Icons/RebuildComms.png"));
		rebuildBaySprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Icons/RebuildBay.png"));
		rebuildScaffoldSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Icons/RebuildScaffold.png"));
		rebuildWingSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Icons/RebuildWing.png"));
		detectSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Icons/Detect.png"));
		signalBoosterSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Status/SignalBooster.png"));
		lessEnergyAllTurnsSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Status/EnergyAllTurns.png"));
		rebuiltWingSprite = helper.Content.Ships.RegisterPart("RebuiltWing", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Rebuild/RebuiltWing.png")).Sprite }).UniqueName;
		rebuiltCannonSprite = helper.Content.Ships.RegisterPart("RebuiltCannon", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Rebuild/RebuiltCannon.png")).Sprite }).UniqueName;
		rebuiltCockpitSprite = helper.Content.Ships.RegisterPart("RebuiltCockpit", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Rebuild/RebuiltCockpit.png")).Sprite }).UniqueName;
		rebuiltBaySprite = helper.Content.Ships.RegisterPart("RebuiltBay", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Rebuild/RebuiltBay.png")).Sprite }).UniqueName;
		rebuiltScaffoldSprite = helper.Content.Ships.RegisterPart("RebuiltScaffold", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Rebuild/RebuiltScaffold.png")).Sprite }).UniqueName;
		rebuiltCommsSprite = helper.Content.Ships.RegisterPart("RebuiltComms", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Rebuild/RebuiltComms.png")).Sprite }).UniqueName;

		stardustSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Luna/Status/Stardust.png"));
		residualDustSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Luna/Status/ResidualDust.png"));
		stardustCostSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Luna/Icons/StardustCost.png"));
		ShimmeredIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Luna/Icons/ShimmeredIcon.png"));
		
		DemonCoreSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Midrow/DemonCore.png"));
		DemonCoreIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/DemonCoreIcon.png"));
		DemonCoreEmptyIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/DemonCoreEmptyIcon.png"));
		AquaCoreSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Midrow/AquaCore.png"));
		AquaCoreIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/AquaCoreIcon.png"));
		AquaCoreEmptyIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/AquaCoreEmptyIcon.png"));
		StoneCoreSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Midrow/StoneCore.png"));
		StoneCoreIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/StoneCoreIcon.png"));
		StoneCoreEmptyIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/StoneCoreEmptyIcon.png"));
		BrimstoneCoreSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Midrow/BrimstoneCore.png"));
		BrimstoneCoreIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/BrimstoneCoreIcon.png"));
		LavaCoreSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Midrow/LavaCore.png"));
		LavaCoreIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/LavaCoreIcon.png"));
		MossCoreSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Midrow/MossCore.png"));
		MossCoreIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/MossCoreIcon.png"));
		InfinityCoreSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Midrow/InfinityCore.png"));
		InfinityCoreIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/InfinityCoreIcon.png"));
		TempShieldDroneSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Midrow/TempShieldDrone.png"));
		TempShieldDroneIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/TempShieldDroneIcon.png"));
		CoreDependentIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Icons/CoreDependentIcon.png"));
		nanomachinesSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Status/Nanomachines.png"));
		bubbleSiphonSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Status/BubbleSiphon.png"));
		
		hoverSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Eva/Status/Hover.png"));
		afterburnerSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Eva/Status/Afterburner.png"));
		hotshotSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Eva/Status/Hotshot.png"));
		tempAfterburnerSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Eva/Status/TempAfterburner.png"));
		MomentumIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Eva/Icons/Momentum.png"));

		AfterburnerButton = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/UI/AfterburnerButton.png"));
		AfterburnerButtonOn = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/UI/AfterburnerButtonOn.png"));

		
		thanatosWingSprite = helper.Content.Ships.RegisterPart("ThanatosWing", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Thanatos/thanatos_wing.png")).Sprite }).UniqueName;
		thanatosCannonSprite = helper.Content.Ships.RegisterPart("ThanatosCannon", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Thanatos/thanatos_cannon.png")).Sprite, 
			DisabledSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Thanatos/thanatos_cannon_inactive.png")).Sprite}).UniqueName;
		thanatosCannonSuperSprite = helper.Content.Ships.RegisterPart("ThanatosCannonSuper", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Thanatos/thanatos_cannon_super.png")).Sprite, 
			DisabledSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Thanatos/thanatos_cannon_inactive_super.png")).Sprite}).UniqueName;
		thanatosCockpitSprite = helper.Content.Ships.RegisterPart("ThanatosCockpit", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Thanatos/thanatos_cockpit.png")).Sprite }).UniqueName;
		thanatosBaySprite = helper.Content.Ships.RegisterPart("ThanatosBay", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Thanatos/thanatos_missile.png")).Sprite }).UniqueName;
		thanatosChassisSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Thanatos/thanatos_chassis.png"));
		vulcanLeftWingSprite = helper.Content.Ships.RegisterPart("VulcanLeftWing", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Vulcan/vulcan_wing0.png")).Sprite }).UniqueName; 
		vulcanMidWingSprite = helper.Content.Ships.RegisterPart("VulcanMidWing", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Vulcan/vulcan_wing1.png")).Sprite }).UniqueName; 
		vulcanRightWingSprite = helper.Content.Ships.RegisterPart("VulcanRightWing", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Vulcan/vulcan_wing2.png")).Sprite }).UniqueName; 
		vulcanCannonSprite = helper.Content.Ships.RegisterPart("VulcanCannon", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Vulcan/vulcan_cannon.png")).Sprite }).UniqueName;
		vulcanCockpitSprite = helper.Content.Ships.RegisterPart("VulcanCockpit", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Vulcan/vulcan_cockpit.png")).Sprite }).UniqueName;
		vulcanBaySprite = helper.Content.Ships.RegisterPart("VulcanBay", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Vulcan/vulcan_missiles.png")).Sprite }).UniqueName;
		vulcanChassisSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Vulcan/vulcan_chassis.png"));
		athenaWingSprite = helper.Content.Ships.RegisterPart("AthenaWing", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Athena/athena_wing.png")).Sprite }).UniqueName;
		athenaCannonSprite = helper.Content.Ships.RegisterPart("AthenaCannon", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Athena/athena_cannon.png")).Sprite }).UniqueName;
		athenaCockpitSprite = helper.Content.Ships.RegisterPart("AthenaCockpit", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Athena/athena_cockpit.png")).Sprite }).UniqueName;
		athenaBaySprite = helper.Content.Ships.RegisterPart("AthenaBay", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Athena/athena_missile.png")).Sprite }).UniqueName;
		athenaChassisSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Athena/athena_chassis.png"));
		neptuneCommsSprite = helper.Content.Ships.RegisterPart("NeptuneComms", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Neptune/neptune_comms.png")).Sprite }).UniqueName;
		neptuneCannonSprite = helper.Content.Ships.RegisterPart("NeptuneCannon", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Neptune/neptune_cannon.png")).Sprite }).UniqueName;
		neptuneCockpitSprite = helper.Content.Ships.RegisterPart("NeptuneCockpit", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Neptune/neptune_cockpit.png")).Sprite }).UniqueName;
		neptuneBaySprite = helper.Content.Ships.RegisterPart("NeptuneBay", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Neptune/neptune_missile.png")).Sprite, 
			DisabledSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Neptune/neptune_missile_inactive.png")).Sprite}).UniqueName;
		neptuneChassisSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Neptune/neptune_chassis.png"));
		hermesWingSprite = helper.Content.Ships.RegisterPart("HermesWing", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Hermes/hermes_wing.png")).Sprite }).UniqueName;
		hermesCannonSprite = helper.Content.Ships.RegisterPart("HermesCannon", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Hermes/hermes_cannon.png")).Sprite }).UniqueName;
		hermesCockpitSprite = helper.Content.Ships.RegisterPart("HermesCockpit", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Hermes/hermes_cockpit.png")).Sprite }).UniqueName;
		hermesBaySprite = helper.Content.Ships.RegisterPart("HermesBay", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/hermes/hermes_missile.png")).Sprite}).UniqueName;
		hermesScaffoldSprite = helper.Content.Ships.RegisterPart("HermesScaffold", new() { Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/hermes/hermes_scaffold.png")).Sprite}).UniqueName;
		hermesChassisSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/hermes/hermes_chassis.png"));
		
		BGJayWorkshopSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Backgrounds/BGJayWorkshop.png"));
		BGJayWorkshopExplodedSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Backgrounds/BGJayWorkshopExploded.png"));
		BGLunaVillageSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Backgrounds/BGLunaVillage.png"));
		BGLunaVillageFireSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Backgrounds/BGLunaVillageFire.png"));
		BGLunaAcademySprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Backgrounds/BGLunaAcademy.png"));
		BGCentiSpaceSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Backgrounds/BGCentiSpace.png"));

		#endregion
		
		this.helper = helper;
		
		Instance = this;
		Harmony = helper.Utilities.Harmony;
		KokoroApi = helper.ModRegistry.GetApi<IKokoroApi>("Shockah.Kokoro")!.V2;
		DuoArtifactsApi = helper.ModRegistry.GetApi<IDuoArtifactsApi>("Shockah.DuoArtifacts");
		ModSettings = helper.Storage.LoadJson<ModSettings>(helper.Storage.GetMainStorageFile("json"));
		

		helper.Events.OnModLoadPhaseFinished += (_, phase) =>
		{
			if (phase != ModLoadPhase.AfterDbInit)
				return;
			foreach (var registerableType in LateRegisterableTypes)
				AccessTools.DeclaredMethod(registerableType, nameof(IRegisterable.Register))?.Invoke(null, [package, helper]);
			foreach (Type type in EnemyTypes) {
				AccessTools.DeclaredMethod(type, nameof(IRegisterableEnemy.Register))?.Invoke(null, [helper]);
			}
			localDB = new(helper, package);
		};
		helper.Events.OnLoadStringsForLocale += (_, thing) =>
		{
			foreach (KeyValuePair<string, string> entry in localDB.GetLocalizationResults())
			{
				thing.Localizations[entry.Key] = entry.Value;
			}
		};


		this.AnyLocalizations = new JsonLocalizationProvider(
			tokenExtractor: new SimpleLocalizationTokenExtractor(),
			localeStreamFunction: locale => package.PackageRoot.GetRelativeFile($"i18n/main-{locale}.json").OpenRead()
		);
		this.Localizations = new MissingPlaceholderLocalizationProvider<IReadOnlyList<string>>(
			new CurrentLocaleOrEnglishLocalizationProvider<IReadOnlyList<string>>(this.AnyLocalizations)
		);
		
		DynamicWidthCardAction.ApplyPatches(Harmony, logger);
		SoulEnergyManager.ApplyPatches(Harmony, logger);
		AHarvestAttack.ApplyPatches(Harmony, logger);
		ReplaceFullBodySprite.ApplyPatches(Harmony, logger);
		StardustManager.ApplyPatches(Harmony, logger);
		ResidualDustManager.ApplyPatches(Harmony, logger);
		Core.ApplyPatches(Harmony, logger);
		
		CullDeck = helper.Content.Decks.RegisterDeck("Cull", new()
		{
			Definition = new() { color = new("272727"), titleColor = new ("b300fa") },
			DefaultCardArt = StableSpr.cards_colorless,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/FrameCommon.png")).Sprite,
			Name = this.AnyLocalizations.Bind(["Cull","character", "name"]).Localize,
			ShineColorOverride = _ => new Color(0, 0, 0),
		});
		JayDeck = helper.Content.Decks.RegisterDeck("Jay", new()
		{
			Definition = new() { color = new("0c4ab0"), titleColor = Colors.white },
			DefaultCardArt = StableSpr.cards_colorless,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/CardFrame.png")).Sprite,
			Name = this.AnyLocalizations.Bind(["Jay","character", "name"]).Localize,
		});
		LunaDeck = helper.Content.Decks.RegisterDeck("Luna", new()
		{
			Definition = new() { color = new("a661cb"), titleColor = Colors.black },
			DefaultCardArt = StableSpr.cards_colorless,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Luna/CardFrame.png")).Sprite,
			Name = this.AnyLocalizations.Bind(["Luna","character", "name"]).Localize,
		});
		CentiDeck = helper.Content.Decks.RegisterDeck("Centi", new()
		{
			Definition = new() { color = new("5f5f5f"), titleColor = Colors.white },
			DefaultCardArt = StableSpr.cards_colorless,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/FrameCommon.png")).Sprite,
			Name = this.AnyLocalizations.Bind(["Centi","character", "name"]).Localize,
			ShineColorOverride = _ => new Color(0, 0, 0),
		});
		EvaDeck = helper.Content.Decks.RegisterDeck("Eva", new()
		{
			Definition = new() { color = new("ff5349"), titleColor = Colors.black },
			DefaultCardArt = StableSpr.cards_colorless,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Eva/CardFrame.png")).Sprite,
			Name = this.AnyLocalizations.Bind(["Eva","character", "name"]).Localize,
		});
		
		foreach (var registerableType in RegisterableTypes)
			AccessTools.DeclaredMethod(registerableType, nameof(IRegisterable.Register))?.Invoke(null, [package, helper]);
		
		#region Cull Character
		
		
		UncommonCullBorder = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/FrameUncommon.png")).Sprite;
		RareCullBorder = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/FrameRare.png")).Sprite;
		CullCharacter = helper.Content.Characters.V2.RegisterPlayableCharacter("Cull", new()
		{
			Deck = CullDeck.Deck,
			Description = this.AnyLocalizations.Bind(["Cull","character", "description"]).Localize,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/CharacterFrame.png")).Sprite,
			NeutralAnimation = new()
			{
				CharacterType = CullDeck.UniqueName,
				LoopTag = "neutral",
				Frames = cullNeutralAnim
			},
			MiniAnimation = new()
			{
				CharacterType = CullDeck.UniqueName,
				LoopTag = "mini",
				Frames = [
					helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Character/mini.png")).Sprite
				]
			},
			Starters = new()
			{
				artifacts = [
					new SoulSiphonArtifact()
				],
				cards = [
					new QuickCastCard(),
					new HarvestCard()
				]
			},
			SoloStarters = new StarterDeck()
			{
				cards = [
					new QuickCastCard(),
					new HarvestCard(),
					new RealignCard(),
					new WillOWispCard(),
					new BasicShieldColorless(),
					new DodgeColorless()
					],
				artifacts = [new SoulSiphonArtifact()]
			},
			ExeCardType = typeof(CullExeCard)
		});
		
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "gameover",
			Frames = Enumerable.Range(0, 1)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/GameOver/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "squint",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/Squint/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "glow",
			Frames = cullGlowAnim
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "nervous",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/Nervous/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "angry",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/Angry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "tear",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/Cry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "sad",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/Sad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "sob",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/Sob/{i}.png")).Sprite)
				.ToList()
		});
		
		
		
		
		
		#region Fem Sprites
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "neutralF",
			Frames = femCullNeutralAnim
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "miniF",
			Frames = femCullMini
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "gameoverF",
			Frames = Enumerable.Range(0, 1)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/GameOverF/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "squintF",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/SquintF/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "glowF",
			Frames = femCullGlowAnim
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "nervousF",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/NervousF/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "angryF",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/AngryF/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "tearF",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/CryF/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "sadF",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/SadF/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CullDeck.UniqueName,
			LoopTag = "sobF",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Cull/Character/SobF/{i}.png")).Sprite)
				.ToList()
		});
		#endregion
		
		SoulEnergyStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("SoulEnergy", new()
		{
			Definition = new()
			{
				icon = soulEnergySprite.Sprite,
				color = new("670099"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Cull", "status", "SoulEnergy", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Cull", "status", "SoulEnergy", "description"])
				.Localize
		});
		FearStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("Fear", new()
		{
			Definition = new()
			{
				icon = fearSprite.Sprite,
				color = new("008c81"),
				isGood = false,
			},
			Name = AnyLocalizations.Bind(["Cull", "status", "Fear", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Cull", "status", "Fear", "description"])
				.Localize
		});
		SoulDrainStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("SoulDrain", new()
		{
			Definition = new()
			{
				icon = soulDrainSprite.Sprite,
				color = new("b80000"),
				isGood = false,
			},
			Name = AnyLocalizations.Bind(["Cull", "status", "SoulDrain", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Cull", "status", "SoulDrain", "description"])
				.Localize
		});
		EmpoweredStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("Empowered", new()
		{
			Definition = new()
			{
				icon = empoweredSprite.Sprite,
				color = new("0062ff"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Cull", "status", "Empowered", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Cull", "status", "Empowered", "description"])
				.Localize
		});
		CloakedStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("Cloaked", new()
		{
			Definition = new()
			{
				icon = cloakedSprite.Sprite,
				color = new("312351"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Cull", "status", "Cloaked", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Cull", "status", "Cloaked", "description"])
				.Localize
		});
		
		//Vault.charsWithLore.Add(CullDeck.Deck);
		CullFullBody = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Character/fullbody.png"));
		FemCullFullBody = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cull/Character/fullbodyF.png"));

		BGRunWin.charFullBodySprites.Add(CullDeck.Deck, CullFullBody.Sprite);
		#endregion
		# region Jay Character
		

		JayCharacter = helper.Content.Characters.V2.RegisterPlayableCharacter("Jay", new()
		{
			Deck = JayDeck.Deck,
			Description = this.AnyLocalizations.Bind(["Jay","character", "description"]).Localize,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/CharacterFrame.png")).Sprite,
			NeutralAnimation = new()
			{
				CharacterType = JayDeck.UniqueName,
				LoopTag = "neutral",
				Frames = Enumerable.Range(0, 4)
					.Select(i =>
						helper.Content.Sprites
							.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/Neutral/{i}.png"))
							.Sprite)
					.ToList()
			},
			MiniAnimation = new()
			{
				CharacterType = JayDeck.UniqueName,
				LoopTag = "mini",
				Frames = [
					helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Character/mini.png")).Sprite
				]
			},
			Starters = new()
			{
				cards = [
					new ReorganizeCard(),
					new SensoryShotCard()
				]
			},
			SoloStarters = new StarterDeck()
			{
				cards = [
					new ReorganizeCard(),
					new SensoryShotCard(),
					new AmplifierCard(),
					new ControlZCard(),
					new CannonColorless(),
					new BasicShieldColorless()
					],
			},
			ExeCardType = typeof(JayExeCard)
		});
		
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = JayDeck.UniqueName,
			LoopTag = "gameover",
			Frames = Enumerable.Range(0, 1)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/GameOver/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = JayDeck.UniqueName,
			LoopTag = "squint",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/Squint/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = JayDeck.UniqueName,
			LoopTag = "nervous",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/Nervous/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = JayDeck.UniqueName,
			LoopTag = "angry",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/Angry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = JayDeck.UniqueName,
			LoopTag = "tear",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/Cry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = JayDeck.UniqueName,
			LoopTag = "sad",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/Sad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = JayDeck.UniqueName,
			LoopTag = "sob",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/Sob/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = JayDeck.UniqueName,
			LoopTag = "damaged",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/Damaged/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = JayDeck.UniqueName,
			LoopTag = "damagedcry",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Jay/Character/DamagedCry/{i}.png")).Sprite)
				.ToList()
		});
		
		SignalBoosterStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("SignalBooster", new()
		{
			Definition = new()
			{
				icon = signalBoosterSprite.Sprite,
				color = new("00eeff"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Jay", "status", "SignalBooster", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Jay", "status", "SignalBooster", "description"])
				.Localize
		});
		LessEnergyAllTurnsStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("LessEnergyAllTurns", new()
		{
			Definition = new()
			{
				icon = lessEnergyAllTurnsSprite.Sprite,
				color = new("9c1824"),
				isGood = false,
			},
			Name = AnyLocalizations.Bind(["Jay", "status", "LessEnergyAllTurns", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Jay", "status", "LessEnergyAllTurns", "description"])
				.Localize
		});
		
		ValvCharacter = helper.Content.Characters.V2.RegisterNonPlayableCharacter("Valv", new NonPlayableCharacterConfigurationV2()
		{
			CharacterType = "valv",
			Name = AnyLocalizations.Bind(["Jay","character", "nameValv"]).Localize,
			
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = ValvCharacter.CharacterType,
			LoopTag = "neutral",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Valv/Neutral/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = ValvCharacter.CharacterType,
			LoopTag = "angry",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Valv/Mad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = ValvCharacter.CharacterType,
			LoopTag = "nervous",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Valv/Nervous/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = ValvCharacter.CharacterType,
			LoopTag = "dead",
			Frames = Enumerable.Range(0, 1)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Valv/Dead/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = ValvCharacter.CharacterType,
			LoopTag = "ghost",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Valv/Ghost/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = ValvCharacter.CharacterType,
			LoopTag = "ghostsad",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Valv/GhostSad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = ValvCharacter.CharacterType,
			LoopTag = "ghostmad",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Valv/GhostMad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = ValvCharacter.CharacterType,
			LoopTag = "fade",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Valv/Fade/{i}.png")).Sprite)
				.ToList()
		});
		
		Vault.charsWithLore.Add(JayDeck.Deck);
		JayFullBody = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Jay/Character/FullBody.png"));
		BGRunWin.charFullBodySprites.Add(JayDeck.Deck, JayFullBody.Sprite);
		# endregion
		#region Luna Character 
		
		
		LunaCharacter = helper.Content.Characters.V2.RegisterPlayableCharacter("Luna", new()
		{
			Deck = LunaDeck.Deck,
			Description = this.AnyLocalizations.Bind(["Luna","character", "description"]).Localize,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Luna/CharacterFrame.png")).Sprite,
			NeutralAnimation = new()
			{
				CharacterType = LunaDeck.UniqueName,
				LoopTag = "neutral",
				Frames = Enumerable.Range(0, 4)
					.Select(i =>
						helper.Content.Sprites
							.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Luna/Character/Neutral/{i}.png"))
							.Sprite)
					.ToList()
			},
			MiniAnimation = new()
			{
				CharacterType = LunaDeck.UniqueName,
				LoopTag = "mini",
				Frames = [
					helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Luna/Character/mini.png")).Sprite
				]
			},
			Starters = new()
			{
				cards = [
					new StarryShieldCard(),
					new ShinyShotCard()
				],
				artifacts = [new LunarPendantArtifact()]
			},
			SoloStarters = new StarterDeck()
			{
				cards = [
					new StarryShieldCard(),
					new ShinyShotCard(),
					new OrionsBeltCard(),
					new PiercingLightCard(),
					new DodgeColorless(),
					new BasicShieldColorless()
					],
			},
			
			ExeCardType = typeof(LunaExeCard)
		});
		
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = LunaDeck.UniqueName,
			LoopTag = "gameover",
			Frames = Enumerable.Range(0, 1)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Luna/Character/GameOver/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = LunaDeck.UniqueName,
			LoopTag = "squint",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Luna/Character/Squint/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = LunaDeck.UniqueName,
			LoopTag = "nervous",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Luna/Character/Nervous/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = LunaDeck.UniqueName,
			LoopTag = "angry",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Luna/Character/Angry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = LunaDeck.UniqueName,
			LoopTag = "tear",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Luna/Character/Cry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = LunaDeck.UniqueName,
			LoopTag = "sad",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Luna/Character/Sad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = LunaDeck.UniqueName,
			LoopTag = "sob",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Luna/Character/Sob/{i}.png")).Sprite)
				.ToList()
		});
		
		
		
		StardustStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("Stardust", new()
		{
			Definition = new()
			{
				icon = stardustSprite.Sprite,
				color = new("a661cb"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Luna", "status", "Stardust", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Luna", "status", "Stardust", "description"])
				.Localize
		});
		ResidualDustStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("ResidualDust", new()
		{
			Definition = new()
			{
				icon = residualDustSprite.Sprite,
				color = new("753399"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Luna", "status", "ResidualDust", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Luna", "status", "ResidualDust", "description"])
				.Localize
		});
		
		ShimmeredTrait = helper.Content.Cards.RegisterTrait("Shimmered", new()
		{
			Name = this.AnyLocalizations.Bind(["Luna","cardtrait", "Shimmered", "name"]).Localize,
			Icon = (state, card) => ShimmeredIcon.Sprite,
			Tooltips = (state, card) => [
				new GlossaryTooltip($"action.{Instance.Package.Manifest.UniqueName}::Shimmered")
				{
					Icon = ShimmeredIcon.Sprite,
					TitleColor = Colors.cardtrait,
					Title = Localizations.Localize(["Luna","cardtrait", "Shimmered", "name"]),
					Description = Localizations.Localize(["Luna","cardtrait", "Shimmered", "description"])
				}
			]
		});
		
		KassCharacter = helper.Content.Characters.V2.RegisterNonPlayableCharacter("Kass", new NonPlayableCharacterConfigurationV2()
		{
			CharacterType = "kass",
			Name = AnyLocalizations.Bind(["Luna","character", "nameKass"]).Localize,
			
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "neutral",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/Neutral/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "smile",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/Smile/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "squint",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/Squint/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "closed",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/Closed/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "mad",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/Mad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "dying",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/Dying/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "dead",
			Frames = Enumerable.Range(0, 1)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/Dead/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "ghost",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/Ghost/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "ghostsad",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/GhostSad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "ghostmad",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/GhostMad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = KassCharacter.CharacterType,
			LoopTag = "fade",
			Frames = Enumerable.Range(0, 4)
				.Select(i =>
					helper.Content.Sprites
						.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Kass/Fade/{i}.png")).Sprite)
				.ToList()
		});
		
		Vault.charsWithLore.Add(LunaDeck.Deck);
		LunaFullBody = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Luna/Character/FullBody.png"));
		BGRunWin.charFullBodySprites.Add(LunaDeck.Deck, LunaFullBody.Sprite);
		# endregion
		#region Centi Character
		
		
		UncommonCentiBorder = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/FrameUncommon.png")).Sprite;
		RareCentiBorder = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/FrameRare.png")).Sprite;
		CentiCharacter = helper.Content.Characters.V2.RegisterPlayableCharacter("Centi", new()
		{
			Deck = CentiDeck.Deck,
			Description = this.AnyLocalizations.Bind(["Centi","character", "description"]).Localize,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/CharacterFrame.png")).Sprite,
			NeutralAnimation = new()
			{
				CharacterType = CentiDeck.UniqueName,
				LoopTag = "neutral",
				Frames = Enumerable.Range(0, 4)
					.Select(i =>
						helper.Content.Sprites
							.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/Neutral/{i}.png"))
							.Sprite)
					.ToList()
			},
			MiniAnimation = new()
			{
				CharacterType = CentiDeck.UniqueName,
				LoopTag = "mini",
				Frames = [
					helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Character/mini.png")).Sprite
				]
			},
			Starters = new()
			{
				cards = [
					new FireAndIceCard(),
					new AgressiveDefenseCard()
				],
			},
			SoloStarters = new StarterDeck()
			{
				cards = [
					new FireAndIceCard(),
					new LifeAndDeathCard(),
					new InstaShieldsCard(),
					new CapacitorSlugCard(),
					new DodgeColorless(),
					new CannonColorless()
					],
			},
			
			ExeCardType = typeof(CentiExeCard)
		});
		
		NanomachinesStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("Nanomachines", new()
		{
			Definition = new()
			{
				icon = nanomachinesSprite.Sprite,
				color = new("a3a3a3"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Centi", "status", "Nanomachines", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Centi", "status", "Nanomachines", "description"])
				.Localize
		});
		BubbleSiphonStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("BubbleSiphon", new()
		{
			Definition = new()
			{
				icon = bubbleSiphonSprite.Sprite,
				color = new("1ccfe2"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Centi", "status", "BubbleSiphon", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Centi", "status", "BubbleSiphon", "description"])
				.Localize
		});
		
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CentiDeck.UniqueName,
			LoopTag = "gameover",
			Frames = Enumerable.Range(0, 1)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/GameOver/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CentiDeck.UniqueName,
			LoopTag = "squint",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/Squint/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CentiDeck.UniqueName,
			LoopTag = "nervous",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/Nervous/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CentiDeck.UniqueName,
			LoopTag = "angry",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/Angry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CentiDeck.UniqueName,
			LoopTag = "cry",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/Cry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CentiDeck.UniqueName,
			LoopTag = "sad",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/Sad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = CentiDeck.UniqueName,
			LoopTag = "sob",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/Sob/{i}.png")).Sprite)
				.ToList()
		});
		
		CoreDependentTrait = helper.Content.Cards.RegisterTrait("CoreDependent", new()
		{
			Name = this.AnyLocalizations.Bind(["Centi","cardtrait", "CoreDependent", "name"]).Localize,
			Icon = (state, card) => CoreDependentIcon.Sprite,
			Tooltips = (state, card) => [
				new GlossaryTooltip($"action.{Instance.Package.Manifest.UniqueName}::CoreDependent")
				{
					Icon = CoreDependentIcon.Sprite,
					TitleColor = Colors.cardtrait,
					Title = Localizations.Localize(["Centi","cardtrait", "CoreDependent", "name"]),
					Description = Localizations.Localize(["Centi","cardtrait", "CoreDependent", "description"])
				}
			]
		});
		
		GuardCharacter = helper.Content.Characters.V2.RegisterNonPlayableCharacter("AVONGuard", new NonPlayableCharacterConfigurationV2()
		{
			CharacterType = "guard",
			Name = AnyLocalizations.Bind(["Centi","character", "nameGuard"]).Localize,
			
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
		{
			CharacterType = GuardCharacter.CharacterType,
			LoopTag = "neutral",
			Frames = Enumerable.Range(0, 1)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Guard/{i}.png")).Sprite)
				.ToList()
		});
		LivingCentiCharacter = helper.Content.Characters.V2.RegisterNonPlayableCharacter("LivingCenti", new NonPlayableCharacterConfigurationV2()
		{
			CharacterType = "livingcenti",
			Name = AnyLocalizations.Bind(["Centi","character", "name"]).Localize,
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
        		{
        			CharacterType = LivingCentiCharacter.CharacterType,
        			LoopTag = "neutral",
        			Frames = Enumerable.Range(0, 4)
        				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/LivingNeutral/{i}.png")).Sprite)
        				.ToList()
        		});
        		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
        		{
        			CharacterType = LivingCentiCharacter.CharacterType,
        			LoopTag = "nervous",
        			Frames = Enumerable.Range(0, 4)
        				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/LivingNervous/{i}.png")).Sprite)
        				.ToList()
        		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = LivingCentiCharacter.CharacterType,
			LoopTag = "ghost",
			Frames = Enumerable.Range(0, 1)
			.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/Ghost/{i}.png")).Sprite)
                				.ToList()
                		});
                		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
                		{
                			CharacterType = LivingCentiCharacter.CharacterType,
                			LoopTag = "fade",
                			Frames = Enumerable.Range(0, 1)
                				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Centi/Character/Ghost/{i}.png")).Sprite)
                				.ToList()
                		});
		
		Vault.charsWithLore.Add(CentiDeck.Deck);
		CentiFullBody = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Centi/Character/FullBody.png"));
		BGRunWin.charFullBodySprites.Add(CentiDeck.Deck, CentiFullBody.Sprite);
		# endregion
		#region Eva Character
		
		
		
		EvaCharacter = helper.Content.Characters.V2.RegisterPlayableCharacter("Eva", new()
		{
			Deck = EvaDeck.Deck,
			Description = this.AnyLocalizations.Bind(["Eva","character", "description"]).Localize,
			BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Eva/CharacterFrame.png")).Sprite,
			NeutralAnimation = new()
			{
				CharacterType = EvaDeck.UniqueName,
				LoopTag = "neutral",
				Frames = Enumerable.Range(0, 4)
					.Select(i =>
						helper.Content.Sprites
							.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Eva/Character/Neutral/{i}.png"))
							.Sprite)
					.ToList()
			},
			MiniAnimation = new()
			{
				CharacterType = EvaDeck.UniqueName,
				LoopTag = "mini",
				Frames = [
					helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Eva/Character/mini.png")).Sprite
				]
			},
			Starters = new()
			{
				cards = [
				new DashCard(),
				new EngageCard()
				]
			},
			SoloStarters = new StarterDeck()
			{
				cards = [
					new JoystickDriftCard(),
					new ClickHeelsCard(),
					new DashCard(),
					new DelayedGratificationCard(),
					new CannonColorless(),
					new BasicShieldColorless()
					],
			},
			ExeCardType = typeof(EvaExeCard)
		});
		
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = EvaDeck.UniqueName,
			LoopTag = "gameover",
			Frames = Enumerable.Range(0, 1)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Eva/Character/GameOver/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = EvaDeck.UniqueName,
			LoopTag = "squint",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Eva/Character/Squint/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = EvaDeck.UniqueName,
			LoopTag = "nervous",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Eva/Character/Nervous/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = EvaDeck.UniqueName,
			LoopTag = "angry",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Eva/Character/Angry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = EvaDeck.UniqueName,
			LoopTag = "tear",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Eva/Character/Cry/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = EvaDeck.UniqueName,
			LoopTag = "sad",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Eva/Character/Sad/{i}.png")).Sprite)
				.ToList()
		});
		helper.Content.Characters.V2.RegisterCharacterAnimation(new()
		{
			CharacterType = EvaDeck.UniqueName,
			LoopTag = "sob",
			Frames = Enumerable.Range(0, 4)
				.Select(i => helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile($"assets/Eva/Character/Sob/{i}.png")).Sprite)
				.ToList()
		});
		
		MomentumTrait = helper.Content.Cards.RegisterTrait("Momentum", new()
		{
			Name = this.AnyLocalizations.Bind(["Eva","cardtrait", "Momentum", "name"]).Localize,
			Icon = (state, card) => MomentumIcon.Sprite,
			Tooltips = (state, card) => [
				new GlossaryTooltip($"action.{Instance.Package.Manifest.UniqueName}::Momentum")
				{
					Icon = MomentumIcon.Sprite,
					TitleColor = Colors.cardtrait,
					Title = Localizations.Localize(["Eva","cardtrait", "Momentum", "name"]),
					Description = Localizations.Localize(["Eva","cardtrait", "Momentum", "description"])
				}
			]
		});
		
		HoverStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("Hover", new()
		{
			Definition = new()
			{
				icon = hoverSprite.Sprite,
				color = new("df7126"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Eva", "status", "Hover", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Eva", "status", "Hover", "description"])
				.Localize
		});
		AfterburnerStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("Afterburner", new()
		{
			Definition = new()
			{
				icon = afterburnerSprite.Sprite,
				color = new("9fd0ff"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Eva", "status", "Afterburner", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Eva", "status", "Afterburner", "description"])
				.Localize
		});
		HotshotStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("Hotshot", new()
		{
			Definition = new()
			{
				icon = hotshotSprite.Sprite,
				color = new("eec39a"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Eva", "status", "Hotshot", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Eva", "status", "Hotshot", "description"])
				.Localize
		});
		TempAfterburnerStatus = ModEntry.Instance.Helper.Content.Statuses.RegisterStatus("TempAfterburner", new()
		{
			Definition = new()
			{
				icon = tempAfterburnerSprite.Sprite,
				color = new("8b9fb3"),
				isGood = true,
			},
			Name = AnyLocalizations.Bind(["Eva", "status", "TempAfterburner", "name"]).Localize,
			Description = AnyLocalizations.Bind(["Eva", "status", "TempAfterburner", "description"])
				.Localize
		});
		
		
		EvaFullBody = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Eva/Character/FullBody.png"));

		#endregion 
		
		#region Ships
		ThanatosShip = helper.Content.Ships.RegisterShip("Thanatos", new ShipConfiguration()
        {
            Ship = new StarterShip()
            {
                ship = new Ship()
                {
                    hull = 10,
                    hullMax = 10,
                    shieldMaxBase = 3,
                    parts =
                    {
                        new Part
                        {
                            type = PType.cannon,
                            skin = thanatosCannonSprite,
                        },
                        new Part
                        {
                            type = PType.wing,
                            skin = thanatosWingSprite,
                        },
                        new Part
                        {
                            type = PType.cockpit,
                            skin = thanatosCockpitSprite,
                        },
                        new Part
                        {
                            type = PType.missiles,
                            skin = thanatosBaySprite,
                        },
                        new Part
                        {
                            type = PType.wing,
                            skin = thanatosWingSprite,
                            flip = true,
                        },
                        new Part
                        {
                            type = PType.cannon,
                            skin = thanatosCannonSprite,
                            active = false,
                            flip = true,
                        }
                    }
                },
                cards =
                {
                    new BasicShieldColorless(),
                    new DodgeColorless(),
                    new CannonColorless(),
                    new CannonColorless()
                },
                artifacts =
                {
                    new ShieldPrep(),
                    new HunterCannonsArtifact()
                }
            },
            ExclusiveArtifactTypes = new HashSet<Type>()
            {
                typeof(HunterCannonsArtifact),
                typeof(ReaperCannonsArtifact)
            },
            UnderChassisSprite = thanatosChassisSprite.Sprite,
            Name = AnyLocalizations.Bind(["ship", "Thanatos", "name"]).Localize,
            Description = AnyLocalizations.Bind(["ship", "Thanatos", "description"]).Localize
        });
		VulcanShip = helper.Content.Ships.RegisterShip("Vulcan", new ShipConfiguration()
        {
            Ship = new StarterShip()
            {
                ship = new Ship()
                {
                    hull = 11,
                    hullMax = 11,
                    shieldMaxBase = 8,
                    parts =
                    {
                        new Part
                        {
                            type = PType.missiles,
                            skin = vulcanBaySprite,
                        },
                        new Part
                        {
                            type = PType.wing,
                            skin = vulcanLeftWingSprite,
                        },
                        new Part
                        {
                            type = PType.cockpit,
                            skin = vulcanCockpitSprite,
                        },
                        new Part
                        {
                            type = PType.cannon,
                            skin = vulcanCannonSprite,
                        },
                        new Part
                        {
                            type = PType.wing,
                            skin = vulcanMidWingSprite,
                            flip = true,
                        },
                        new Part
                        {
	                        type = PType.wing,
	                        skin = vulcanRightWingSprite,
	                        flip = true
                        },
                    }
                },
                cards =
                {
                    new BasicShieldColorless(),
                    new DodgeColorless(),
                    new CannonColorless()
                },
                artifacts =
                {
                    new ShieldPrep(),
                    new VulcanPlatingArtifact()
                }
            },
            ExclusiveArtifactTypes = new HashSet<Type>()
            {
	            typeof(VulcanPlatingArtifact),
	            typeof(KineticReboundArtifact)
            },
            UnderChassisSprite = vulcanChassisSprite.Sprite,
            Name = AnyLocalizations.Bind(["ship", "Vulcan", "name"]).Localize,
            Description = AnyLocalizations.Bind(["ship", "Vulcan", "description"]).Localize
        });
		AthenaShip = helper.Content.Ships.RegisterShip("Athena", new ShipConfiguration()
        {
            Ship = new StarterShip()
            {
                ship = new Ship()
                {
                    hull = 9,
                    hullMax = 9,
                    shieldMaxBase = 6,
                    parts =
                    {
                        new Part
                        {
                            type = PType.wing,
                            skin = athenaWingSprite,
                        },
                        new Part
                        {
                            type = PType.cockpit,
                            skin = athenaCockpitSprite,
                        },
                        new Part
                        {
	                        type = PType.cannon,
	                        skin = athenaCannonSprite,
                        },
                        new Part
                        {
	                        type = PType.missiles,
	                        skin = athenaBaySprite,
                        },
                        new Part
                        {
                            type = PType.wing,
                            skin = athenaWingSprite,
                            flip = true,
                        },
                    }
                },
                cards =
                {
	                new BasicShotDualCard(),
	                new BasicShotDualCard(),
	                new BasicDodgeDualCard(),
	                new BasicShieldDualCard(),
                },
                artifacts =
                {
                    new ShieldPrep(),
                    new BattleTacticsArtifact(),
                }
            },
            ExclusiveArtifactTypes = new HashSet<Type>()
            {
                typeof(BattleTacticsArtifact),
                typeof(EndlessPreparationsArtifact)
            },
            UnderChassisSprite = athenaChassisSprite.Sprite,
            Name = AnyLocalizations.Bind(["ship", "Athena", "name"]).Localize,
            Description = AnyLocalizations.Bind(["ship", "Athena", "description"]).Localize
        });
		NeptuneShip = helper.Content.Ships.RegisterShip("Neptune", new ShipConfiguration()
        {
            Ship = new StarterShip()
            {
                ship = new Ship()
                {
                    hull = 9,
                    hullMax = 9,
                    shieldMaxBase = 4,
                    parts =
                    {
                        new Part
                        {
                            type = PType.missiles,
                            skin = neptuneBaySprite,
                        },
                        new Part
                        {
                            type = PType.cannon,
                            skin = neptuneCannonSprite,
                        },
                        new Part
                        {
	                        type = PType.cockpit,
	                        skin = neptuneCockpitSprite,
                        },
                        new Part
                        {
	                        type = PType.comms,
	                        skin = neptuneCommsSprite,
                        },
                        new Part
                        {
                            type = PType.missiles,
                            skin = neptuneBaySprite,
                            flip = true,
                            active = false
                        },
                    }
                },
                cards =
                {
	                new BasicShieldColorless(),
	                new DodgeColorless(),
	                new CannonColorless(),
	                new BasicLaunchCard()
                },
                artifacts =
                {
                    new ShieldPrep(),
                    new BubbleGeneratorArtifact()
                }
            },
            ExclusiveArtifactTypes = new HashSet<Type>()
            {
				typeof(BubbleGeneratorArtifact),
				typeof(NaniteBubblesArtifact)
            },
            UnderChassisSprite = neptuneChassisSprite.Sprite,
            Name = AnyLocalizations.Bind(["ship", "Neptune", "name"]).Localize,
            Description = AnyLocalizations.Bind(["ship", "Neptune", "description"]).Localize
        });
		HermesShip = helper.Content.Ships.RegisterShip("Hermes", new ShipConfiguration()
        {
            Ship = new StarterShip()
            {
                ship = new Ship()
                {
                    hull = 10,
                    hullMax = 10,
                    shieldMaxBase = 5,
                    parts =
                    {
                        new Part
                        {
                            type = PType.wing,
                            skin = hermesWingSprite,
                        },
                        new Part
                        {
                            type = PType.empty,
                            skin = hermesScaffoldSprite,
                        },
                        new Part
                        {
                            type = PType.cannon,
                            skin = hermesCannonSprite,
                        },
                        new Part
                        {
                            type = PType.cockpit,
                            skin = hermesCockpitSprite,
                        },
                        new Part
                        {
                            type = PType.missiles,
                            skin = hermesBaySprite
                        },
                        new Part
                        {
	                        type = PType.empty,
	                        skin = hermesScaffoldSprite,
	                        flip = true
                        },
                        new Part
                        {
	                        type = PType.wing,
	                        skin = hermesWingSprite,
	                        flip = true
                        },
                    }
                },
                cards =
                {
                    new BasicShieldColorless(),
                    new DodgeColorless(),
                    new CannonColorless(),
                    new CannonColorless()
                },
                artifacts =
                {
                    new ShieldPrep(),
                    new ErrantControlsArtifact()
                }
            },
            ExclusiveArtifactTypes = new HashSet<Type>()
            {
                typeof(ErrantControlsArtifact),
                typeof(HyperdriveFuelArtifact)
            },
            UnderChassisSprite = hermesChassisSprite.Sprite,
            Name = AnyLocalizations.Bind(["ship", "Hermes", "name"]).Localize,
            Description = AnyLocalizations.Bind(["ship", "Hermes", "description"]).Localize
        });
		#endregion
		
		DB.backgrounds.Add("BGJayWorkshop", typeof(Backgrounds.BGJayWorkshop));
		DB.backgrounds.Add("BGLunaAcademy", typeof(Backgrounds.BGLunaAcademy));
		DB.backgrounds.Add("BGCentiSpace", typeof(Backgrounds.BGCentiSpace));
		
		DB.backgrounds.Add("BGBattleMemory", typeof(Backgrounds.BGBattleMemory));
		DB.backgrounds.Add("BGRunWinCustom", typeof(Backgrounds.BGRunWinCustom));

		helper.ModRegistry.AwaitApi<IMoreDifficultiesApi>(
			"TheJazMaster.MoreDifficulties",
			new SemanticVersion(1, 3, 0),
			api =>
			{
				api.RegisterAltStarters(
					deck: CullDeck.Deck,
					starterDeck: new StarterDeck
					{
						artifacts =
						[
							new SoulSiphonArtifact()
						],
						cards =
						[
							new RealignCard(),
							new WillOWispCard()
						]
					}
				);
				api.RegisterAltStarters(
					deck: JayDeck.Deck,
					starterDeck: new StarterDeck
					{
						cards =
						[
							new ShiftCard(),
							new ReadTheContractCard()
						]
					}
				);
				api.RegisterAltStarters(
					deck: LunaDeck.Deck,
					starterDeck: new StarterDeck
					{
						artifacts =
						[
							new LunarPendantArtifact()
						],
						cards =
							[
								new BulletWardCard(),
								new ShillelaghCard()
							]
					}
					);
				api.RegisterAltStarters(
					deck: CentiDeck.Deck,
					starterDeck: new StarterDeck
					{
						cards =
						[
							new LifeAndDeathCard(),
							new PunishmentCard()
						]
					}
				);
				api.RegisterAltStarters(
					deck: EvaDeck.Deck,
					starterDeck: new StarterDeck
					{
						cards =
						[
							new ShimmyCard(),
							new RevEnginesCard()
						]
					}
				);
			});
		
		_ = new CombatDialogueAll();
		_ = new EventDialogueAll();
		
		_ = new SoulEnergyManager();
		_ = new FearManager();
		_ = new SoulDrainManager();
		_ = new EmpoweredManager();
		_ = new CloakedManager();
		_ = new CardDialogueCull();
		_ = new MemoryDialogueCull();		
		_ = new StoryDialogueCull();
		_ = new SoulPortraitManager();
		_ = new AnimationHandler();

		_ = new LessEnergyAllTurnsManager();
		_ = new APartModManager();
		_ = new AFactoryResetManager();
		_ = new CardDialogueJay();
		_ = new MemoryDialogueJay();		
		_ = new StoryDialogueJay();

		_ = new StardustManager();
		_ = new ResidualDustManager();
		_ = new StardustCostManager();
		_ = new ShimmeredManager();
		_ = new CardDialogueLuna();
		_ = new MemoryDialogueLuna();		
		_ = new StoryDialogueLuna();

		_ = new CoreDependentManager();
		_ = new DemonCoreCheckManager();
		_ = new StoneCoreCheckManager();
		_ = new AquaCoreCheckManager();		
		_ = new NanomachinesManager();
		_ = new BubbleSiphonManager();
		_ = new CardDialogueCenti();
		_ = new StoryDialogueCenti();
		_ = new MemoryDialogueCenti();
		
		_ = new MomentumManager();
		_ = new HotshotManager();
		_ = new HoverManager();
		_ = new AfterburnerManager();
		
		_ = new Backgrounds();
		
		SetUpModSettings(helper);
	}


	public override object? GetApi(IModManifest requestingMod)
		=> new ApiImplementation();

	internal static Rarity GetCardRarity(Type type)
	{
		if (RareCardTypes.Contains(type))
			return Rarity.rare;
		if (UncommonCardTypes.Contains(type))
			return Rarity.uncommon;
		return Rarity.common;
	}

	internal static ArtifactPool[] GetArtifactPools(Type type)
	{
		if (BossArtifacts.Contains(type))
			return [ArtifactPool.Boss];
		if (CommonArtifacts.Contains(type))
			return [ArtifactPool.Common];
		return [];
	}
	
	private void SetUpModSettings(IModHelper helper) {
		if (helper.ModRegistry.GetApi<IModSettingsApi>("Nickel.ModSettings") is { } settingsApi) {
			settingsApi.RegisterModSettings(settingsApi.MakeList(SettingsEntries)
				.SubscribeToOnMenuClose(_ => {
					helper.Storage.SaveJson(helper.Storage.GetMainStorageFile("json"), ModSettings);
				}));
			SettingsEntries.Add(settingsApi.MakeCheckbox(
				() => Localizations.Localize(["settings", "Fem Cull", "name"]),
				() => ModSettings.femCull,
				(_, _, to) => ModSettings.femCull = to)
				.SetTooltips(() => [
				new GlossaryTooltip("boafsettings.femcull")
				{
					Description = Localizations.Localize(["settings", "Fem Cull", "desc"])
				}
			]));
		}
	}
	
	
}
class ModSettings {
	public readonly Dictionary<string, bool> enemiesDisabled = [];
	public bool femCull = false;
}
