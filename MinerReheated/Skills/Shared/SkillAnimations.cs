using MinerReheated.Assets;
using R2API.Models;
using UnityEngine;

namespace MinerReheated.Skills.Shared;

internal static class SkillAnimations
{
    public static Parameter PlaybackRate(string name) => new() { Name = name, Type = ParameterType.Float, Value = 1f };

    public static State HoldingState(string name, AnimationClip clip, string playbackRate, bool writeDefaultValues = true) => new()
    {
        Name = name,
        Clip = clip,
        SpeedParam = playbackRate,
        Speed = 1f,
        WriteDefaultValues = writeDefaultValues,
    };

    public static State ExitingState(string name, AnimationClip clip, string playbackRate, float exitTime, float blendOut, bool writeDefaultValues = true)
    {
        var state = HoldingState(name, clip, playbackRate, writeDefaultValues);
        state.Transitions.Add(new Transition
        {
            DestinationStateName = MinerModel.EmptyState,
            HasExitTime = true,
            ExitTime = exitTime,
            HasFixedDuration = true,
            TransitionDuration = blendOut,
        });

        return state;
    }
}
