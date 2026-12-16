using MinerReheated.Assets;
using RoR2;
using UnityEngine;

namespace MinerReheated.Heat.Visuals;

public class ScorchingLook : MonoBehaviour
{
    private static readonly string ScorchingSound = "Play_mage_m1_impact";

    private CharacterBody _body;
    private CharacterModel _model;
    private TemporaryOverlayInstance _overlay;
    private ParticleSystem _jet;
    private bool _jetHidden;

    private bool Showing => _model;

    private void Awake() => _body = GetComponent<CharacterBody>();

    private void Update()
    {
        var scorching = _body.IsScorching();

        if (scorching && !Showing)
            StartShowing();
        else if (!scorching && Showing)
            StopShowing();

        if (Showing)
            HideJetWhileInvisible();
    }

    private void OnDestroy() => StopShowing();

    private void StartShowing()
    {
        var modelTransform = _body.modelLocator ? _body.modelLocator.modelTransform : null;
        _model = modelTransform
            ? modelTransform.GetComponent<CharacterModel>()
            : null;

        if (!Showing)
            return;

        _overlay = FireOverlay.Add(_model.transform, ReheatedBundle.ScorchingOverlay);
        _model.forceUpdate = true;
        Util.PlaySound(ScorchingSound, gameObject);

        if (!_jet)
            _jet = ScorchingJet.Attach(_model.transform, BodyCatalog.GetBodyPrefab(_body.bodyIndex).GetComponent<ModelLocator>().modelTransform);

        if (_jet)
            _jet.Play();
    }

    private void StopShowing()
    {
        RemoveOverlay();

        if (!Showing)
            return;

        if (_jet)
            _jet.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        ScorchingPalette.Restore(_model);
        _model.forceUpdate = true;
        _model = null;
    }

    private void RemoveOverlay()
    {
        if (_overlay == null)
            return;

        FireOverlay.Remove(_overlay);
        _overlay = null;
    }

    private void HideJetWhileInvisible()
    {
        var hidden = _model.visibility == VisibilityLevel.Invisible;
        if (!_jet || hidden == _jetHidden)
            return;

        _jetHidden = hidden;

        foreach (var renderer in _jet.GetComponentsInChildren<ParticleSystemRenderer>())
            renderer.forceRenderingOff = hidden;
    }
}
