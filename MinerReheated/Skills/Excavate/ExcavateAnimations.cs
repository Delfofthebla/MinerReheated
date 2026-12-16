using MinerReheated.Assets;
using MinerReheated.Skills.Shared;
using R2API;

namespace MinerReheated.Skills.Excavate;

internal static class ExcavateAnimations
{
    public static readonly string PlaybackRate = "Excavate.playbackRate";
    public static readonly string Swing1State = "ExcavateSwing1";
    public static readonly string Swing2State = "ExcavateSwing2";
    public static readonly string CrushState = "ExcavateCrush";

    public static void AddTo(AnimatorModifications modifications)
    {
        modifications.NewParameters.Add(SkillAnimations.PlaybackRate(PlaybackRate));
        modifications.NewStates[MinerModel.PickLayer] =
        [
            SkillAnimations.ExitingState(Swing1State, ReheatedBundle.ExcavateSwing1, PlaybackRate, exitTime: 0.97f, blendOut: 0.03f),
            SkillAnimations.ExitingState(Swing2State, ReheatedBundle.ExcavateSwing2, PlaybackRate, exitTime: 0.92f, blendOut: 0.05f),
        ];
        modifications.NewStates[MinerModel.GestureLayer] =
        [
            SkillAnimations.ExitingState(CrushState, ReheatedBundle.ExcavateCrush, PlaybackRate, exitTime: 0.87f, blendOut: 0.06f, writeDefaultValues: false),
        ];
    }
}
