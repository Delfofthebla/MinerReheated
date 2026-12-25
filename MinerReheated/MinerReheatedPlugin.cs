using AncientScepter;
using BepInEx;
using BepInEx.Logging;
using MinerReheated.Assets;
using MinerReheated.Heat;
using MinerReheated.Patches;
using MinerReheated.Settings;
using MinerReheated.Skills.DrillCharge;
using MinerReheated.Skills.Excavate;
using MinerReheated.Skills.Shared;
using MinerReheated.Skills.ToTheStars;
using MinerReheated.Survivor;
using R2API;
using R2API.ContentManagement;
using R2API.Networking;
using R2API.Utils;
using RoR2;
using ShaderSwapper;
using MinerPlugin = DiggerPlugin.DiggerPlugin;
using Path = System.IO.Path;
using SurvariantsPlugin = Survariants.Survariants;

namespace MinerReheated;

[BepInPlugin(GUID, NAME, VERSION)]
[BepInDependency(MinerPlugin.MODUID)]
[BepInDependency(SurvariantsPlugin.PluginGUID)]
[BepInDependency(AnimationsAPI.PluginGUID)]
[BepInDependency(R2APIContentManager.PluginGUID)]
[BepInDependency(DamageAPI.PluginGUID)]
[BepInDependency(LanguageAPI.PluginGUID)]
[BepInDependency(NetworkingAPI.PluginGUID)]
[BepInDependency(PrefabAPI.PluginGUID)]
[BepInDependency(AncientScepterMain.ModGuid, BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency(RiskOfOptionsMenu.GUID, BepInDependency.DependencyFlags.SoftDependency)]
[NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.EveryoneNeedSameModVersion)]
public class MinerReheatedPlugin : BaseUnityPlugin
{
    public const string GUID = "com.Delfofthebla.MinerReheated";
    public const string NAME = "MinerReheated";
    public const string VERSION = "1.0.0";

    private static readonly string LanguageFile = "MinerReheated.language";

    internal static ManualLogSource Log { get; private set; }
    internal static MinerSettings Settings { get; private set; }

    private void Awake()
    {
        Log = Logger;
        Settings = new MinerSettings(Config);
        LanguageAPI.AddPath(Path.Combine(Path.GetDirectoryName(Info.Location), LanguageFile));

        GameAssets.Load();
        var bundle = ReheatedBundle.Load();
        StartCoroutine(bundle.UpgradeStubbedShadersAsync());
        StartCoroutine(bundle.UpgradeStubbedTexturesAsync());
        StarFlame.Register();
        ScorchingBuff.Register();
        NetworkSounds.Register();
        Stagger.Register();
        Carry.Register();
        DrillCues.Register();
        MinerSkills.Install();
        ReheatedMiner.Install();
        ScorchingPalettePatch.Install();
        CharacterPassThroughPatch.Install();
        GoldRushRemovalPatch.Install();
        SharedSkinsPatch.Install();

        Settings.Changed += ApplySettings;
        HostSettingsSync.Install(ApplySettings);
        RoR2Application.onLoad += ApplySettings;
        Language.onCurrentLanguageChanged += SkillDescriptions.Apply;

        RiskOfOptionsMenu.Register(this, Log);
    }

    private static void ApplySettings()
    {
        MinerTuning.Apply();
        SkillDescriptions.Apply();
    }
}
