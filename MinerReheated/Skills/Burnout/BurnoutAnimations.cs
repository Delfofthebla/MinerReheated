using EntityStates;
using MinerReheated.Assets;
using MinerReheated.Skills.Shared;
using R2API;
using UnityEngine;

namespace MinerReheated.Skills.Burnout;

internal static class BurnoutAnimations
{
    private static readonly string WindupState = "BurnoutWindup";
    private static readonly string WindupPlaybackRate = "BurnoutWindup.playbackRate";
    private static readonly string ReleaseState = "BurnoutRelease";
    private static readonly string ReleasePlaybackRate = "BurnoutRelease.playbackRate";
    private static readonly float MinDuration = 0.05f;
    private static readonly float CrossfadeDuration = 0.05f;

    public static void AddTo(AnimatorModifications modifications)
    {
        modifications.NewParameters.AddRange([SkillAnimations.PlaybackRate(WindupPlaybackRate), SkillAnimations.PlaybackRate(ReleasePlaybackRate)]);
        modifications.NewStates[MinerModel.FullBodyLayer] =
        [
            SkillAnimations.HoldingState(WindupState, ReheatedBundle.BurnoutWindup, WindupPlaybackRate),
            SkillAnimations.ExitingState(ReleaseState, ReheatedBundle.BurnoutRelease, ReleasePlaybackRate, exitTime: 0.75f, blendOut: 0.17f),
        ];
    }

    public static void PlayWindup(BaseState state, float duration) => Play(state, WindupState, WindupPlaybackRate, duration);

    public static void PlayRelease(BaseState state, float duration) => Play(state, ReleaseState, ReleasePlaybackRate, duration);

    private static void Play(BaseState state, string animation, string playbackRate, float duration)
        => state.PlayCrossfade(MinerModel.FullBodyLayer, animation, playbackRate, Mathf.Max(duration, MinDuration), CrossfadeDuration);
}
