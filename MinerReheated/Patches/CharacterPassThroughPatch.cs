using System;
using System.Collections.Generic;
using System.Reflection;
using MonoMod.RuntimeDetour;
using RoR2;
using UnityEngine;

namespace MinerReheated.Patches;

internal static class CharacterPassThroughPatch
{
    private static readonly MethodInfo IsColliderValidForCollisions = typeof(CharacterMotor).GetMethod(nameof(CharacterMotor.IsColliderValidForCollisions));
    private static readonly HashSet<CharacterMotor> _passingMotors = [];
    private static Hook _collisionHook;

    public static void Install() => _collisionHook = new Hook(IsColliderValidForCollisions, IgnoreCharactersWhilePassing);
    public static void Begin(CharacterMotor motor) => _passingMotors.Add(motor);
    public static void End(CharacterMotor motor) => _passingMotors.Remove(motor);

    // The game's fake actor layers skip characters by ignoring the whole Default layer, and some stage ground is annoyingly, built on that layer too. Maybe this will fix it.
    private static bool IgnoreCharactersWhilePassing(Func<CharacterMotor, Collider, bool> orig, CharacterMotor self, Collider collider)
        => orig(self, collider) && (!_passingMotors.Contains(self) || !BelongsToCharacter(collider));

    private static bool BelongsToCharacter(Collider collider)
        => collider.attachedRigidbody && collider.attachedRigidbody.TryGetComponent<CharacterBody>(out _);
}
