using MinerReheated.Assets;
using UnityEngine;

namespace MinerReheated.Heat.Visuals;

internal static class ScorchingJet
{
    public static ParticleSystem Attach(Transform modelTransform, Transform restingModelTransform)
    {
        var chest = modelTransform.GetComponent<ChildLocator>().FindChild(MinerModel.Chest);
        var restingChest = restingModelTransform.GetComponent<ChildLocator>().FindChild(MinerModel.Chest);
        if (!chest || !restingChest || !ReheatedBundle.ScorchingJet)
            return null;

        var modelFromChest = restingChest.worldToLocalMatrix * restingModelTransform.localToWorldMatrix;

        var jet = Object.Instantiate(ReheatedBundle.ScorchingJet, chest, false).transform;
        jet.localPosition = modelFromChest.GetColumn(3);
        jet.localRotation = modelFromChest.rotation;
        jet.localScale = modelFromChest.lossyScale;

        return jet.GetComponent<ParticleSystem>();
    }
}
