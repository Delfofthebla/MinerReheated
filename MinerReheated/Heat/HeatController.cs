using MinerReheated.Assets;
using R2API.Networking;
using RoR2;
using RoR2.HudOverlay;
using UnityEngine;

namespace MinerReheated.Heat;

public class HeatController : MonoBehaviour
{
    public static readonly float MaxHeat = 100f;

    private static readonly string BarChildLocatorEntry = "CrosshairExtras";
    private static readonly int HeatParameter = Animator.StringToHash("heat");
    private static readonly int ScorchingParameter = Animator.StringToHash("scorching");

    private CharacterBody _body;
    private OverlayController _barOverlay;
    private Animator _bar;

    public float Heat { get; private set; }
    public bool IsScorching { get; private set; }

    public void AddHeat(float amount)
    {
        Heat = Mathf.Min(MaxHeat, Heat + amount);

        if (!IsScorching && Heat >= MaxHeat)
            StartScorching();
    }

    public void Spend(float amount)
    {
        if (IsScorching)
            Burn(amount);
        else
            Heat = Mathf.Max(0f, Heat - amount);
    }

    private void Awake() => _body = GetComponent<CharacterBody>();

    private void FixedUpdate()
    {
        if (!_body.hasEffectiveAuthority)
            return;

        UpdateHeat(Time.fixedDeltaTime);
        UpdateHud();
    }

    private void OnDestroy()
    {
        if (_barOverlay != null)
            HudOverlayManager.RemoveOverlay(_barOverlay);
    }

    private void UpdateHeat(float deltaTime)
    {
        if (IsScorching)
            Burn(MaxHeat / MinerReheatedPlugin.Settings.ScorchingDuration.Value * deltaTime);
    }

    private void Burn(float amount)
    {
        Heat = Mathf.Max(0f, Heat - amount);

        if (Heat <= 0f)
            StopScorching();
    }

    private void StartScorching()
    {
        IsScorching = true;
        _body.AddBuffAuthority(ScorchingBuff.Def.buffIndex);
    }

    private void StopScorching()
    {
        IsScorching = false;
        _body.RemoveBuffAuthority(ScorchingBuff.Def.buffIndex);
    }

    private void UpdateHud()
    {
        if (_barOverlay == null)
            AddHeatBar();

        if (!_bar)
            return;

        _bar.SetFloat(HeatParameter, Heat / MaxHeat);
        _bar.SetBool(ScorchingParameter, IsScorching);
    }

    private void AddHeatBar()
    {
        _barOverlay = HudOverlayManager.AddOverlay(gameObject, new OverlayCreationParams { prefab = ReheatedBundle.HeatBar, childLocatorEntry = BarChildLocatorEntry });
        _barOverlay.onInstanceAdded += (_, instance) => _bar = instance.GetComponent<Animator>();
        _barOverlay.onInstanceRemove += (_, _) => _bar = null;
    }
}
