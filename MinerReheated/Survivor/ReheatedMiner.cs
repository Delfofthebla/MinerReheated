using System;
using System.Linq;
using DiggerPlugin;
using MinerReheated.Assets;
using MinerReheated.Patches;
using MonoMod.RuntimeDetour;
using R2API;
using RoR2;
using Survariants;
using UnityEngine;
using MinerPlugin = DiggerPlugin.DiggerPlugin;
using Object = UnityEngine.Object;

namespace MinerReheated.Survivor;

internal static class ReheatedMiner
{
    private static readonly string BodyName = "MinerReheatedBody";
    private static readonly string MasterName = "MinerReheatedMonsterMaster";
    private static readonly string SurvivorName = "MinerReheated";
    private static readonly string NameToken = "MINER_NAME";
    private static readonly string DescriptionToken = "MINERREHEATED_DESCRIPTION";
    private static readonly string OutroFlavorToken = "MINERREHEATED_OUTRO_FLAVOR";
    private static readonly string VariantNameToken = "MINERREHEATED_VARIANT_NAME";
    private static readonly string VariantDescriptionToken = "MINERREHEATED_VARIANT_DESCRIPTION";
    private static readonly string[] CommandoLeftovers = ["ModelBase", "CameraPivot", "AimOrigin"];

    private static Hook _minerStartHook;
    private static SurvivorDef _survivorDef;
    private static CharacterBody _body;

    public static GameObject BodyPrefab { get; private set; }
    public static BodyIndex BodyIndex => _body ? _body.bodyIndex : BodyIndex.None;

    public static void Install()
    {
        _minerStartHook = new Hook(MinerMethods.Start, CreateAfterMiner);
        RoR2Application.onLoad += AddAsMinerVariant;
    }

    private static void CreateAfterMiner(Action<MinerPlugin> orig, MinerPlugin self)
    {
        orig(self);

        BodyPrefab = MinerPlugin.characterBodyPrefab.InstantiateClone(BodyName);
        _body = BodyPrefab.GetComponent<CharacterBody>();
        _body.portraitIcon = ReheatedBundle.Portrait.texture;
        DestroyCommandoLeftovers(BodyPrefab);
        MinerSkills.AddTo(BodyPrefab);
        ContentAddition.AddBody(BodyPrefab);

        _survivorDef = CreateSurvivor(BodyPrefab);
        ContentAddition.AddSurvivorDef(_survivorDef);
        ContentAddition.AddMaster(CreateMaster(self.doppelganger, BodyPrefab));
    }

    // The basemod clones commando's body and does some fucky stuff with it. He destroys it, but not until it's too late for it to screw us over on skins. We have to destroy it immediately.
    private static void DestroyCommandoLeftovers(GameObject body)
    {
        var minerModelBase = body.GetComponent<ModelLocator>().modelTransform.parent;
        var leftovers = body.transform.Cast<Transform>().Where(child => child != minerModelBase && CommandoLeftovers.Contains(child.name)).ToList();

        foreach (var leftover in leftovers)
            Object.DestroyImmediate(leftover.gameObject);
    }

    private static SurvivorDef CreateSurvivor(GameObject body)
    {
        var survivor = ScriptableObject.CreateInstance<SurvivorDef>();
        ((Object)survivor).name = SurvivorName;
        survivor.cachedName = SurvivorName;
        survivor.displayNameToken = NameToken;
        survivor.descriptionToken = DescriptionToken;
        survivor.outroFlavorToken = OutroFlavorToken;
        survivor.primaryColor = MinerPlugin.characterColor;
        survivor.bodyPrefab = body;
        survivor.displayPrefab = MinerPlugin.characterDisplay;
        survivor.unlockableDef = Unlockables.diggerUnlockableDef;
        survivor.hidden = true;

        return survivor;
    }

    private static GameObject CreateMaster(GameObject minerMaster, GameObject body)
    {
        var master = minerMaster.InstantiateClone(MasterName);
        master.GetComponent<CharacterMaster>().bodyPrefab = body;

        return master;
    }

    private static void AddAsMinerVariant()
    {
        var minerSurvivor = SurvivorCatalog.FindSurvivorDefFromBody(MinerPlugin.characterBodyPrefab);
        if (!_survivorDef || !minerSurvivor)
        {
            MinerReheatedPlugin.Log.LogError("Miner Reheated wasn't created, so it isn't added to Miner's variants.");
            return;
        }

        var variant = ScriptableObject.CreateInstance<SurvivorVariantDef>();
        variant.Icon = ReheatedBundle.Portrait;
        variant.name = SurvivorName;
        variant.TargetSurvivor = minerSurvivor;
        variant.VariantSurvivor = _survivorDef;
        variant.DisplayName = VariantNameToken;
        variant.Description = VariantDescriptionToken;

        SurvivorVariantCatalog.AddSurvivorVariant(variant);
    }
}
