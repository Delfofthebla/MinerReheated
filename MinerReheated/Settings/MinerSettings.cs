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
    private static readonly AcceptableValueRange<float> StaggerDurationRange = new(0f, 2f);
    private static readonly AcceptableValueRange<float> ProcCoefficientRange = new(0f, 3f);
    private static readonly AcceptableValueRange<float> ShakeRange = new(0f, 10f);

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

    public HostSyncedSetting<float> DrillChargeCooldown { get; }
    public HostSyncedSetting<float> DrillChargeTapDamage { get; }
    public HostSyncedSetting<float> DrillChargeDamage { get; }
    public HostSyncedSetting<float> DrillChargeProcCoefficient { get; }
    public ConfigEntry<float> DrillChargeScreenShakeStrength { get; }

    public HostSyncedSetting<float> BackblastCooldown { get; }
    public HostSyncedSetting<float> BackblastDamage { get; }
    public HostSyncedSetting<float> BackblastScorchingDamage { get; }

    public HostSyncedSetting<float> BurnoutCooldown { get; }
    public HostSyncedSetting<float> BurnoutDamage { get; }
    public HostSyncedSetting<float> BurnoutHeatGain { get; }

    public HostSyncedSetting<float> ToTheStarsCooldown { get; }
    public HostSyncedSetting<float> ToTheStarsDamage { get; }
    public HostSyncedSetting<float> ToTheStarsShotProcCoefficient { get; }
    public HostSyncedSetting<float> ToTheStarsScorchingWidthPercent { get; }
    public HostSyncedSetting<float> ToTheStarsScorchingHeightPercent { get; }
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
            "Seconds a full bar of Heat lasts while Scorching.",
            DurationRange);

        ExcavateDamage = Bind(
            ExcavateSection,
            "Damage",
            280f,
            "Damage of each strike.",
            DamageRange);
        ExcavateScorchingDamage = Bind(
            ExcavateSection,
            "Scorching Damage",
            280f,
            "Damage of each crushing strike while Scorching.",
            DamageRange);
        ExcavateScorchingFollowUpDamage = Bind(
            ExcavateSection,
            "Scorching Follow-Up Damage",
            90f,
            "Damage of the second hit after each crushing strike. It has a proc coefficient of 0.5 and builds no Heat.",
            DamageRange);
        ExcavateStaggerChance = Bind(
            ExcavateSection,
            "Stagger Chance",
            33f,
            "Percent chance that a strike staggers each enemy it hits. 0 disables it and removes it from the ability description.",
            PercentRange);
        ExcavateStaggerDuration = Bind(
            ExcavateSection,
            "Stagger Duration",
            1f,
            "Seconds that Excavate staggers enemies for. 0 disables it and removes it from the ability description.",
            StaggerDurationRange);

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
            240f,
            "Damage the ability deals on the first hit.",
            DamageRange);
        DrillChargeDamage = Bind(
            SecondarySection,
            "Damage",
            130f,
            "Damage of each hit while held past the tap. Hits come 7 times a second, scaling with attack speed.",
            DamageRange);
        DrillChargeProcCoefficient = Bind(
            SecondarySection,
            "Proc Coefficient",
            1f,
            "Proc coefficient of each hit.",
            ProcCoefficientRange);

        BackblastCooldown = Bind(
            UtilitySection,
            "Cooldown",
            5f,
            "Cooldown in seconds.",
            CooldownRange);
        BackblastDamage = Bind(
            UtilitySection,
            "Damage",
            330f,
            "Damage of the blast.",
            DamageRange);
        BackblastScorchingDamage = Bind(
            UtilitySection,
            "Scorching Damage",
            480f,
            "Damage of the blast while Scorching.",
            DamageRange);

        BurnoutCooldown = Bind(
            BurnoutSection,
            "Cooldown",
            5f,
            "Cooldown in seconds.",
            CooldownRange);
        BurnoutDamage = Bind(
            BurnoutSection,
            "Damage",
            1000f,
            "Damage of the explosion.",
            DamageRange);
        BurnoutHeatGain = Bind(
            BurnoutSection,
            "Heat Gain",
            25f,
            "Heat gained on each cast. Cannot take you above Miner's maximum of 100.",
            HeatRange);

        ToTheStarsCooldown = Bind(
            SpecialSection,
            "Cooldown",
            6f,
            "Cooldown in seconds. Also applies to Starbound.",
            CooldownRange);
        ToTheStarsDamage = Bind(
            SpecialSection,
            "Damage",
            130f,
            "Damage of each shot.",
            DamageRange);
        ToTheStarsShotProcCoefficient = Bind(
            SpecialSection,
            "Shot Proc Coefficient",
            0.5f,
            "Proc coefficient of each shot. Also applies to Starbound.",
            ProcCoefficientRange);
        ToTheStarsScorchingWidthPercent = Bind(
            SpecialSection,
            "Scorching Blast Width",
            0f,
            "Percent each column of fire widens while Scorching. Also applies to Starbound.",
            PercentRange);
        ToTheStarsScorchingHeightPercent = Bind(
            SpecialSection,
            "Scorching Blast Height",
            35f,
            "Percent each column of fire grows taller while Scorching. Also applies to Starbound.",
            PercentRange);
        StarboundDamage = Bind(
            SpecialSection,
            "Starbound Damage",
            140f,
            "Damage of each of Starbound's shots.",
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
