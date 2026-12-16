using System.IO;
using UnityEngine;

namespace MinerReheated.Assets;

internal static class ReheatedBundle
{
    private static readonly string ResourceName = "minerreheated";

    public static Sprite Portrait { get; private set; }
    public static GameObject HeatBar { get; private set; }
    public static Sprite ScorchingIcon { get; private set; }
    public static Sprite BurnoutIcon { get; private set; }
    public static Material MinerScorching { get; private set; }
    public static Material ScorchingOverlay { get; private set; }
    public static Texture2D ScorchingRamp { get; private set; }
    public static GameObject ScorchingJet { get; private set; }
    public static AnimationClip ExcavateSwing1 { get; private set; }
    public static AnimationClip ExcavateSwing2 { get; private set; }
    public static AnimationClip ExcavateCrush { get; private set; }
    public static AnimationClip BurnoutWindup { get; private set; }
    public static AnimationClip BurnoutRelease { get; private set; }
    public static GameObject BurnoutInhale { get; private set; }
    public static GameObject StarFlame { get; private set; }

    public static AssetBundle Load()
    {
        using var stream = typeof(ReheatedBundle).Assembly.GetManifestResourceStream(ResourceName);
        using var memory = new MemoryStream();
        stream.CopyTo(memory);

        var bundle = AssetBundle.LoadFromMemory(memory.ToArray());
        Portrait = bundle.LoadAsset<Sprite>("Portrait");
        HeatBar = bundle.LoadAsset<GameObject>("HeatBar");
        ScorchingIcon = bundle.LoadAsset<Sprite>("Scorching");
        BurnoutIcon = bundle.LoadAsset<Sprite>("Burnout");
        MinerScorching = bundle.LoadAsset<Material>("MatMinerScorching");
        ScorchingOverlay = bundle.LoadAsset<Material>("MatScorchingOverlay");
        ScorchingRamp = bundle.LoadAsset<Texture2D>("ScorchingRamp");
        ScorchingJet = bundle.LoadAsset<GameObject>("ScorchingJet");
        ExcavateSwing1 = bundle.LoadAsset<AnimationClip>("ExcavateSwing1");
        ExcavateSwing2 = bundle.LoadAsset<AnimationClip>("ExcavateSwing2");
        ExcavateCrush = bundle.LoadAsset<AnimationClip>("ExcavateCrush");
        BurnoutWindup = bundle.LoadAsset<AnimationClip>("BurnoutWindup");
        BurnoutRelease = bundle.LoadAsset<AnimationClip>("BurnoutRelease");
        BurnoutInhale = bundle.LoadAsset<GameObject>("BurnoutInhale");
        StarFlame = bundle.LoadAsset<GameObject>("StarFlame");

        return bundle;
    }
}
