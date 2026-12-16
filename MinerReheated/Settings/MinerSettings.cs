using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;

namespace MinerReheated.Settings;

internal sealed class MinerSettings
{
    private static readonly string BaseStatsSection = "Base Stats";
    private static readonly string PassiveSection = "Heat";
    private static readonly string ExcavateSection = "Excavate";
    private static readonly string SecondarySection = "Drill Charge";
    private static readonly string UtilitySection = "Backblast";
    private static readonly string BurnoutSection = "Burnout";
    private static readonly string SpecialSection = "To the Stars";

    private static readonly AcceptableValueRange<float> HealthRange = new(1f, 1000f);
    private static readonly AcceptableValueRange<float> RegenRange = new(0f, 20f);
    private static readonly AcceptableValueRange<float> ArmorRange = new(-50f, 200f);
    private static readonly AcceptableValueRange<float> BaseDamageRange = new(1f, 100f);
    private static readonly AcceptableValueRange<float> HeatRange = new(0f, 100f);
    private static readonly AcceptableValueRange<float> DurationRange = new(1f, 60f);
    private static readonly AcceptableValueRange<float> CooldownRange = new(0.5f, 30f);
    private static readonly AcceptableValueRange<float> PercentRange = new(0f, 100f);
    private static readonly AcceptableValueRange<float> DamageRange = new(0f, 2000f);
    private static readonly AcceptableValueRange<float> PushPercentRange = new(0f, 200f);
    private static readonly AcceptableValueRange<float> RecoveryRange = new(0f, 1f);
    private static readonly AcceptableValueRange<float> WindupRange = new(0f, 2f);
    private static readonly AcceptableValueRange<float> RadiusRange = new(5f, 30f);
    private static readonly AcceptableValueRange<float> ReachBehindRange = new(0f, 10f);
    private static readonly AcceptableValueRange<float> StunDurationRange = new(0f, 1f);
    private static readonly AcceptableValueRange<float> StaggerDurationRange = new(0f, 2f);
    private static readonly AcceptableValueRange<float> StaggerCooldownRange = new(0f, 10f);
    private static readonly AcceptableValueRange<float> DrillSpeedRange = new(10f, 150f);
    private static readonly AcceptableValueRange<float> LaunchSpeedRange = new(10f, 150f);
    private static readonly AcceptableValueRange<float> HoldDurationRange = new(0.1f, 1f);
    private static readonly AcceptableValueRange<float> TurnRateRange = new(0f, 360f);
    private static readonly AcceptableValueRange<float> AngleRange = new(0f, 90f);
    private static readonly AcceptableValueRange<float> ProcCoefficientRange = new(0f, 3f);
    private static readonly AcceptableValueRange<float> ShakeRange = new(0f, 10f);
    private static readonly AcceptableValueRange<int> ShotCountRange = new(4, 11);
    private static readonly AcceptableValueRange<float> EruptionDistanceRange = new(0f, 20f);
    private static readonly AcceptableValueRange<float> ShotDelayRange = new(0.1f, 1.5f);
    private static readonly AcceptableValueRange<float> RingRadiusRange = new(0f, 30f);
    private static readonly AcceptableValueRange<float> BlastSizeRange = new(1f, 30f);

    private readonly ConfigFile _config;
    private readonly List<IHostSyncedSetting> _settings = [];

    public event Action Changed;

    public HostSyncedSetting<float> BaseHealth { get; }
    public HostSyncedSetting<float> BaseRegen { get; }
    public HostSyncedSetting<float> BaseArmor { get; }
    public HostSyncedSetting<float> BaseDamage { get; }

    public HostSyncedSetting<float> ScorchingDuration { get; }

    public HostSyncedSetting<float> ExcavateDamage { get; }
    public HostSyncedSetting<float> ExcavateScorchingDamage { get; }
    public HostSyncedSetting<float> ExcavateScorchingFollowUpDamage { get; }
    public HostSyncedSetting<float> ExcavateStaggerChance { get; }
    public HostSyncedSetting<float> ExcavateStaggerDuration { get; }
    public HostSyncedSetting<float> ExcavateStaggerCooldown { get; }

    public HostSyncedSetting<float> DrillChargeCooldown { get; }
    public HostSyncedSetting<float> DrillChargeTapDamage { get; }
    public HostSyncedSetting<float> DrillChargeDamage { get; }
    public HostSyncedSetting<float> DrillChargeProcCoefficient { get; }
    public HostSyncedSetting<float> DrillChargeStunDuration { get; }
    public HostSyncedSetting<float> DrillChargeRecovery { get; }
    public HostSyncedSetting<float> DrillChargeDashSpeed { get; }
    public HostSyncedSetting<float> DrillChargeTurnRate { get; }
    public HostSyncedSetting<float> DrillChargeMaxUpwardAngle { get; }
    public HostSyncedSetting<float> DrillChargeMaxDownwardAngle { get; }
    public HostSyncedSetting<float> DrillChargeGravityPercent { get; }
    public HostSyncedSetting<float> DrillChargeHeatDrain { get; }
    public ConfigEntry<float> DrillChargeScreenShakeStrength { get; }

    public HostSyncedSetting<float> BackblastCooldown { get; }
    public HostSyncedSetting<float> BackblastDamage { get; }
    public HostSyncedSetting<float> BackblastScorchingDamage { get; }
    public HostSyncedSetting<float> BackblastRadius { get; }
    public HostSyncedSetting<float> BackblastReachBehind { get; }
    public HostSyncedSetting<float> BackblastLaunchSpeed { get; }
    public HostSyncedSetting<float> BackblastHoldDuration { get; }
    public HostSyncedSetting<float> BackblastScorchingHoldDuration { get; }
    public HostSyncedSetting<float> BackblastRecovery { get; }
    public HostSyncedSetting<float> BackblastPushStrengthPercent { get; }
    public HostSyncedSetting<float> BackblastMaxUpwardAngle { get; }
    public HostSyncedSetting<float> BackblastMaxDownwardAngle { get; }

    public HostSyncedSetting<float> BurnoutCooldown { get; }
    public HostSyncedSetting<float> BurnoutDamage { get; }
    public HostSyncedSetting<float> BurnoutHealthCost { get; }
    public HostSyncedSetting<float> BurnoutHeatGain { get; }
    public HostSyncedSetting<float> BurnoutRadius { get; }
    public HostSyncedSetting<float> BurnoutPullRadius { get; }
    public HostSyncedSetting<float> BurnoutPullStrengthPercent { get; }
    public HostSyncedSetting<float> BurnoutWindup { get; }
    public HostSyncedSetting<float> BurnoutWindupMoveSpeed { get; }
    public HostSyncedSetting<float> BurnoutRecovery { get; }

    public HostSyncedSetting<float> ToTheStarsCooldown { get; }
    public HostSyncedSetting<float> ToTheStarsHorizontalSpeedKeptPercent { get; }
    public HostSyncedSetting<float> ToTheStarsChainedLaunchStrengthPercent { get; }
    public HostSyncedSetting<float> ToTheStarsShotDelay { get; }
    public HostSyncedSetting<int> ToTheStarsShotCount { get; }
    public HostSyncedSetting<float> ToTheStarsDamage { get; }
    public HostSyncedSetting<float> ToTheStarsShotProcCoefficient { get; }
    public HostSyncedSetting<float> ToTheStarsRingRadius { get; }
    public HostSyncedSetting<float> ToTheStarsMinEruptionDistance { get; }
    public HostSyncedSetting<float> ToTheStarsBlastRadius { get; }
    public HostSyncedSetting<float> ToTheStarsBlastHeight { get; }
    public HostSyncedSetting<float> ToTheStarsScorchingWidthPercent { get; }
    public HostSyncedSetting<float> ToTheStarsScorchingHeightPercent { get; }
    public HostSyncedSetting<float> ToTheStarsChainedSpreadReductionPercent { get; }
    public HostSyncedSetting<int> StarboundShotCount { get; }
    public HostSyncedSetting<float> StarboundDamage { get; }

    public MinerSettings(ConfigFile config)
    {
        _config = config;

        BaseHealth = Bind(
            BaseStatsSection,
            "Base Health",
            170f,
            "Maximum health at level 1."
                + "\nMinerUnearthed: 140"
                + "\nMercenary, Commando: 110"
                + "\nLoader, Acrid: 160"
                + "\nDrifter: 170",
            HealthRange);
        BaseRegen = Bind(
            BaseStatsSection,
            "Base Regen",
            2.5f,
            "Health regenerated per second at level 1."
                + "\nMinerUnearthed: 1"
                + "\nMost survivors: 1"
                + "\nLoader, Acrid: 2.5",
            RegenRange);
        BaseArmor = Bind(
            BaseStatsSection,
            "Base Armor",
            20f,
            "Armor at level 1."
                + "\nMinerUnearthed: 20"
                + "\nMercenary, Loader, Acrid: 20"
                + "\nCommando: 0",
            ArmorRange);
        BaseDamage = Bind(
            BaseStatsSection,
            "Base Damage",
            12f,
            "Base damage at level 1."
                + "\nMinerUnearthed: 12"
                + "\nMost survivors: 12"
                + "\nAcrid: 15",
            BaseDamageRange);

        ScorchingDuration = Bind(
            PassiveSection,
            "Scorching Duration",
            15f,
            "Seconds a full bar of Heat lasts while Scorching."
                + "\nRisk of Rain Returns: 17"
                + "\nVoid Fiend's corrupted mode: 15",
            DurationRange);

        ExcavateDamage = Bind(
            ExcavateSection,
            "Damage",
            290f,
            "Damage of each strike, in percent."
                + "\nMinerUnearthed's Gouge: 270"
                + "\nMinerUnearthed's Crush: 360"
                + "\nRisk of Rain Returns: 160",
            DamageRange);
        ExcavateScorchingDamage = Bind(
            ExcavateSection,
            "Scorching Damage",
            290f,
            "Damage of each crushing strike while Scorching, in percent."
                + "\nRisk of Rain Returns: 160, the same as a swing",
            DamageRange);
        ExcavateScorchingFollowUpDamage = Bind(
            ExcavateSection,
            "Scorching Follow-Up Damage",
            97f,
            "Damage of the second hit after each crushing strike, in percent. It has a proc coefficient of 0.5 and builds no Heat."
                + "\nRisk of Rain Returns: 53, a third of the strike",
            DamageRange);
        ExcavateStaggerChance = Bind(
            ExcavateSection,
            "Stagger Chance",
            33f,
            "Chance in percent that a strike staggers each enemy it hits. 0 disables it.",
            PercentRange);
        ExcavateStaggerDuration = Bind(
            ExcavateSection,
            "Stagger Duration",
            1f,
            "Seconds that Excavate staggers enemies for. 0 disables it.",
            StaggerDurationRange);
        ExcavateStaggerCooldown = Bind(
            ExcavateSection,
            "Stagger Cooldown",
            4f,
            "Seconds after a stagger before Excavate can stagger that enemy again, for every player.",
            StaggerCooldownRange);

        DrillChargeScreenShakeStrength = BindLocal(
            SecondarySection,
            "Screen Shake Strength",
            2f,
            "Camera shake strength when a pulse lands, stronger the heavier the enemy. 0 disables it.",
            ShakeRange);
        DrillChargeCooldown = Bind(
            SecondarySection,
            "Cooldown",
            6f,
            "Cooldown in seconds, starting when the dash ends.",
            CooldownRange);
        DrillChargeTapDamage = Bind(
            SecondarySection,
            "Tap Damage",
            250f,
            "Damage of the tap, in percent. It hits each enemy once."
                + "\nRisk of Rain Returns: 150, once per tap",
            DamageRange);
        DrillChargeDamage = Bind(
            SecondarySection,
            "Damage",
            150f,
            "Damage of each hit while held past the tap, in percent. Hits come 7 times a second, faster with attack speed."
                + "\nRisk of Rain Returns: 150, about 4 times a second",
            DamageRange);
        DrillChargeProcCoefficient = Bind(
            SecondarySection,
            "Proc Coefficient",
            1f,
            "Proc coefficient of each hit.",
            ProcCoefficientRange);
        DrillChargeStunDuration = Bind(
            SecondarySection,
            "Stun Duration",
            0f,
            "Seconds each hit stuns enemies. 0 disables it.",
            StunDurationRange);
        DrillChargeRecovery = Bind(
            SecondarySection,
            "Recovery",
            0.25f,
            "Seconds of endlag after each Drill Charge cast. Can be interrupted by other abilities, but not Excavate.",
            RecoveryRange);
        DrillChargeDashSpeed = Bind(
            SecondarySection,
            "Dash Speed",
            55f,
            "Meters per second the dash travels, before movement speed bonuses.",
            DrillSpeedRange);
        DrillChargeTurnRate = Bind(
            SecondarySection,
            "Turn Rate",
            50f,
            "Degrees per second the dash turns toward where Miner aims. 0 locks it to the starting direction.",
            TurnRateRange);
        DrillChargeMaxUpwardAngle = Bind(
            SecondarySection,
            "Max Upward Angle",
            30f,
            "Steepest upward dash angle, in degrees above horizontal.",
            AngleRange);
        DrillChargeMaxDownwardAngle = Bind(
            SecondarySection,
            "Max Downward Angle",
            45f,
            "Steepest downward dash angle, in degrees below horizontal.",
            AngleRange);
        DrillChargeGravityPercent = Bind(
            SecondarySection,
            "Gravity",
            50f,
            "Percent of normal gravity that pulls Miner down while drilling. Each pulse that connects stops his fall.",
            PercentRange);
        DrillChargeHeatDrain = Bind(
            SecondarySection,
            "Heat Drain",
            50f,
            "Heat drained per second while the button is held past the tap."
                + "\nRisk of Rain Returns: 66",
            HeatRange);

        BackblastCooldown = Bind(
            UtilitySection,
            "Cooldown",
            5f,
            "Cooldown in seconds, starting when the blast ends.",
            CooldownRange);
        BackblastDamage = Bind(
            UtilitySection,
            "Damage",
            340f,
            "Damage of the blast, in percent. It hits when the hold ends.",
            DamageRange);
        BackblastScorchingDamage = Bind(
            UtilitySection,
            "Scorching Damage",
            510f,
            "Damage of the blast while Scorching, in percent.",
            DamageRange);
        BackblastRadius = Bind(
            UtilitySection,
            "Radius",
            14f,
            "Radius of the blast, in meters. It hits a half-sphere along Miner's aim, measured from the middle of its flat back."
                + "\nMinerUnearthed: a 14 m sphere centered 2 m ahead of Miner",
            RadiusRange);
        BackblastReachBehind = Bind(
            UtilitySection,
            "Reach Behind",
            2f,
            "Meters behind Miner the blast's flat back sits. Nothing farther behind him is hit.",
            ReachBehindRange);
        BackblastLaunchSpeed = Bind(
            UtilitySection,
            "Launch Speed",
            65f,
            "Meters per second the blast launches Miner at. He keeps this speed until the launch ends, though gravity still slows an upward launch."
                + "\nMinerUnearthed: 80, slowed by braking",
            LaunchSpeedRange);
        BackblastHoldDuration = Bind(
            UtilitySection,
            "Hold Duration",
            0.35f,
            "Longest time in seconds the launch lasts while the button is held. Enemies are pushed for this long."
                + "\nMinerUnearthed: 0.35",
            HoldDurationRange);
        BackblastScorchingHoldDuration = Bind(
            UtilitySection,
            "Scorching Hold Duration",
            0.45f,
            "Longest time in seconds the launch lasts while the button is held during Scorching."
                + "\nRisk of Rain Returns: 1.5 times as far as outside Scorching",
            HoldDurationRange);
        BackblastRecovery = Bind(
            UtilitySection,
            "Recovery",
            0.6f,
            "Seconds of endlag after each Backblast. Can be interrupted by other abilities, but not Excavate.",
            RecoveryRange);
        BackblastPushStrengthPercent = Bind(
            UtilitySection,
            "Push Strength",
            50f,
            "Distance enemies are pushed, in percent of how far a full hold launches Miner outside Scorching. 0 disables it."
                + "\nLarger and heavier enemies are pushed less.",
            PushPercentRange);
        BackblastMaxUpwardAngle = Bind(
            UtilitySection,
            "Max Upward Angle",
            45f,
            "Steepest upward launch angle, in degrees above horizontal.",
            AngleRange);
        BackblastMaxDownwardAngle = Bind(
            UtilitySection,
            "Max Downward Angle",
            45f,
            "Steepest downward launch angle, in degrees below horizontal.",
            AngleRange);

        BurnoutCooldown = Bind(
            BurnoutSection,
            "Cooldown",
            5f,
            "Cooldown in seconds, starting when it explodes.",
            CooldownRange);
        BurnoutDamage = Bind(
            BurnoutSection,
            "Damage",
            1000f,
            "Damage of the explosion, in percent."
                + "\nRisk of Rain Returns: 500, against Backblast's 200",
            DamageRange);
        BurnoutHealthCost = Bind(
            BurnoutSection,
            "Health Cost",
            25f,
            "Percent of maximum health each cast costs. Like Void Fiend's Suppress, it ignores armor and can't kill Miner. 0 disables it.",
            PercentRange);
        BurnoutHeatGain = Bind(
            BurnoutSection,
            "Heat Gain",
            25f,
            "Heat gained on each cast, out of 100.",
            HeatRange);
        BurnoutRadius = Bind(
            BurnoutSection,
            "Radius",
            14f,
            "Radius of the explosion, in meters."
                + "\nBackblast: 14"
                + "\nGasoline: 12, +4 per stack",
            RadiusRange);
        BurnoutPullRadius = Bind(
            BurnoutSection,
            "Pull Radius",
            20f,
            "Radius of the windup's pull, in meters.",
            RadiusRange);
        BurnoutPullStrengthPercent = Bind(
            BurnoutSection,
            "Pull Strength",
            80f,
            "Distance enemies within Pull Radius are pulled toward Miner, in percent of the 10 m Drill Charge throws them when it ends."
                + " They land 0.1 seconds before the explosion, never closer than 3 m. 0 disables it."
                + "\nLarger and heavier enemies are pulled less.",
            PushPercentRange);
        BurnoutWindup = Bind(
            BurnoutSection,
            "Windup",
            0.45f,
            "Seconds from the cast to the explosion, divided by attack speed. Never under 0.3, so pulled enemies land first.",
            WindupRange);
        BurnoutWindupMoveSpeed = Bind(
            BurnoutSection,
            "Windup Move Speed",
            30f,
            "Percent of movement speed Miner keeps while winding up. He can't jump, but gravity and momentum still apply, and momentum in the air fades slowly.",
            PercentRange);
        BurnoutRecovery = Bind(
            BurnoutSection,
            "Recovery",
            0.55f,
            "Seconds of endlag after the explosion, divided by attack speed.",
            RecoveryRange);

        ToTheStarsCooldown = Bind(
            SpecialSection,
            "Cooldown",
            6f,
            "Cooldown in seconds. Also applies to Starbound.",
            CooldownRange);
        ToTheStarsHorizontalSpeedKeptPercent = Bind(
            SpecialSection,
            "Horizontal Speed Kept",
            60f,
            "Percent of Miner's horizontal speed kept when he launches. Also applies to Starbound.",
            PercentRange);
        ToTheStarsChainedLaunchStrengthPercent = Bind(
            SpecialSection,
            "Chained Launch Strength",
            75f,
            "Percent of launch speed for subsequent casts while holding the button during Scorching. Prevents you from flying to the moon. Taps retain full strength. Also applies to Starbound.",
            PercentRange);
        ToTheStarsShotDelay = Bind(
            SpecialSection,
            "Shot Delay",
            0.45f,
            "Seconds after the launch the shots fire. Also applies to Starbound.",
            ShotDelayRange);
        ToTheStarsShotCount = Bind(
            SpecialSection,
            "Shot Count",
            6,
            "Number of shots: one below Miner and the rest in a ring around him.",
            ShotCountRange);
        ToTheStarsDamage = Bind(
            SpecialSection,
            "Damage",
            130f,
            "Damage of each shot, in percent.",
            DamageRange);
        ToTheStarsShotProcCoefficient = Bind(
            SpecialSection,
            "Shot Proc Coefficient",
            0.5f,
            "Proc coefficient of each shot. Also applies to Starbound.",
            ProcCoefficientRange);
        ToTheStarsRingRadius = Bind(
            SpecialSection,
            "Ring Radius",
            10f,
            "Meters from Miner to each shot in the ring. Also applies to Starbound.",
            RingRadiusRange);
        ToTheStarsMinEruptionDistance = Bind(
            SpecialSection,
            "Min Eruption Distance",
            10f,
            "Meters a shot falls from Miner before it can erupt on an enemy. A shot that hits an enemy sooner erupts at this distance, or at the ground if that comes first."
                + " Also applies to Starbound.",
            EruptionDistanceRange);
        ToTheStarsBlastRadius = Bind(
            SpecialSection,
            "Blast Radius",
            5f,
            "Radius in meters of each shot's column of fire. Also applies to Starbound.",
            BlastSizeRange);
        ToTheStarsBlastHeight = Bind(
            SpecialSection,
            "Blast Height",
            7f,
            "Height in meters of each shot's column of fire, rising from where the shot stops. Also applies to Starbound.",
            BlastSizeRange);
        ToTheStarsScorchingWidthPercent = Bind(
            SpecialSection,
            "Scorching Blast Width",
            0f,
            "Percent each column of fire widens while Scorching. Also applies to Starbound.",
            PercentRange);
        ToTheStarsScorchingHeightPercent = Bind(
            SpecialSection,
            "Scorching Blast Height",
            30f,
            "Percent each column of fire grows taller while Scorching. Also applies to Starbound.",
            PercentRange);
        ToTheStarsChainedSpreadReductionPercent = Bind(
            SpecialSection,
            "Chained Spread Reduction",
            20f,
            "Percent the ring of shots narrows on each chained cast while Scorching. Also applies to Starbound.",
            PercentRange);
        StarboundShotCount = Bind(
            SpecialSection,
            "Starbound Shot Count",
            8,
            "Number of Starbound's shots: one below Miner and the rest in a ring around him. Starbound is To the Stars' Ancient Scepter upgrade.",
            ShotCountRange);
        StarboundDamage = Bind(
            SpecialSection,
            "Starbound Damage",
            140f,
            "Damage of each of Starbound's shots, in percent.",
            DamageRange);
    }

    public Dictionary<int, string> SerializeLocalValues() => _settings.ToDictionary(setting => setting.SyncKey, setting => setting.SerializedLocalValue);

    public IReadOnlyList<string> UseHostValues(IReadOnlyDictionary<int, string> hostValues)
    {
        var missingFromHost = new List<string>();

        foreach (var setting in _settings)
        {
            if (hostValues.TryGetValue(setting.SyncKey, out var hostValue))
            {
                setting.UseHostValue(hostValue);
                continue;
            }

            setting.UseDefaultValue();
            missingFromHost.Add(setting.Name);
        }

        return missingFromHost;
    }

    public void UseLocalValues()
    {
        foreach (var setting in _settings)
            setting.UseLocalValue();
    }

    private HostSyncedSetting<T> Bind<T>(string section, string key, T defaultValue, string description, AcceptableValueBase acceptableValues = null)
    {
        var entry = _config.Bind(section, key, defaultValue, new ConfigDescription(description, acceptableValues));
        entry.SettingChanged += (_, _) => Changed?.Invoke();

        var setting = new HostSyncedSetting<T>(entry);
        _settings.Add(setting);

        return setting;
    }

    private ConfigEntry<T> BindLocal<T>(string section, string key, T defaultValue, string description, AcceptableValueBase acceptableValues)
        => _config.Bind(section, key, defaultValue, new ConfigDescription(description, acceptableValues));
}
