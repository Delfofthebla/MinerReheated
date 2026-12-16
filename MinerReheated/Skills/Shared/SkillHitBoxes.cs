using RoR2;
using UnityEngine;

namespace MinerReheated.Skills.Shared;

internal static class SkillHitBoxes
{
    public static readonly string ExcavateSwing = "ExcavateSwing";
    public static readonly string ExcavateCrush = "ExcavateCrush";
    public static readonly string DrillCharge = "DrillCharge";

    private static readonly Vector3 ExcavateSwingOffset = new(0f, 1.25f, 2f);
    private static readonly Vector3 ExcavateSwingSize = new(7f, 4.5f, 6f);
    private static readonly Vector3 ExcavateCrushOffset = new(0f, 1.5f, 2.5f);
    private static readonly Vector3 ExcavateCrushSize = new(5f, 6f, 6f);
    private static readonly Vector3 DrillChargeOffset = new(0f, 0.9f, 0f);
    private static readonly Vector3 DrillChargeSize = new(2.8f, 2.4f, 2.8f);

    public static void AddTo(GameObject body)
    {
        var model = body.GetComponent<ModelLocator>().modelTransform;

        Add(model, ExcavateSwing, ExcavateSwingOffset, ExcavateSwingSize);
        Add(model, ExcavateCrush, ExcavateCrushOffset, ExcavateCrushSize);
        Add(model, DrillCharge, DrillChargeOffset, DrillChargeSize);
    }

    private static void Add(Transform model, string groupName, Vector3 offset, Vector3 size)
    {
        var box = new GameObject(groupName);
        box.transform.SetParent(model, false);
        box.transform.localPosition = offset;
        box.transform.localScale = size;

        var group = model.gameObject.AddComponent<HitBoxGroup>();
        group.groupName = groupName;
        group.hitBoxes = [box.AddComponent<HitBox>()];
    }
}
