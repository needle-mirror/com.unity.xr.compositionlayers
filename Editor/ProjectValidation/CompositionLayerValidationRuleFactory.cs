#if UNITY_EDITOR
namespace UnityEditor.XR.CompositionLayers.Editor.ProjectValidation
{
    /// <summary>
    /// Validation rule generator for shared validation rules between multiple features.
    /// </summary>
    static class CompositionLayerBuildValidationRuleFactory
    {
        const string k_PreferencesUpgradeGuideUrl =
            "https://docs.unity3d.com/Packages/com.unity.xr.compositionlayers@7.0/" +
            "manual/upgrade-guide-7.0.html#composition-layers-preferences";

        internal static CompositionLayerValidationRule CreateLeftoverPreferencesRule(
            CompositionLayersPreferencesCheck check)
        {
            return new CompositionLayerValidationRule
            {
                Message = "The CompositionLayersPreferences asset is deprecated as of Composition Layers " +
                    "7.0.0-pre.1. Its settings, \"Emulation in Scene\", \"Emulation In Play Mode\" and " +
                    "\"Display Angles As\", are no longer used, and the asset is safe to delete.",
                CheckPredicate = () => !check.HasLeftoverAssets(),
                FixIt = check.DeleteLeftoverAssets,
                FixItAutomatic = true,
                FixItMessage = "Delete every CompositionLayersPreferences asset in the project.",
                HelpLink = k_PreferencesUpgradeGuideUrl,
                Error = false,
                requiresActiveManager = false,
            };
        }

#if UNITY_RENDER_PIPELINES_UNIVERSAL
        internal static CompositionLayerValidationRule CreateHDRRuleForURP(BuildTargetGroup buildTargetGroup)
        {
            return new CompositionLayerValidationRule
            {
                Message = "Disable HDR on Universal Render Pipeline Asset to enable composition layer support.",
                CheckPredicate = () =>
                {
                    foreach (var urpAsset in CompositionLayerValidationRules.GetURPAssetsForBuildTarget(buildTargetGroup))
                        if (urpAsset != null && urpAsset.supportsHDR)
                            return false;

                    return true;
                },
                FixIt = () => CompositionLayerValidationRules.DisableHDROnURPAssets(buildTargetGroup),
                FixItAutomatic = true,
                FixItMessage = "Open Graphics Settings to disable HDR on Universal Render Pipeline Asset.",
                Error = false,
                buildTargetGroup = buildTargetGroup
            };
        }

        internal static CompositionLayerValidationRule CreateAlphaProcessingRuleForURP(BuildTargetGroup buildTargetGroup)
        {
            return new CompositionLayerValidationRule
            {
                Message = "Enable **Post-processing** > **Alpha processing** on your Universal Render Pipeline asset if your project uses transparent composition layers (Quad, Cylinder, Equirect, Cubemap, or Projection Eye Rig). If your project only uses Passthrough, you can leave it disabled for better performance.",
                CheckPredicate = () =>
                {
                    foreach (var urpAsset in CompositionLayerValidationRules.GetURPAssetsForBuildTarget(buildTargetGroup))
                        if (urpAsset != null && !urpAsset.allowPostProcessAlphaOutput)
                            return false;

                    return true;
                },
                FixIt = () => CompositionLayerValidationRules.OpenFirstURPAssetWithAlphaOutputOff(buildTargetGroup),
                FixItAutomatic = false,
                FixItMessage = "Open the Universal Render Pipeline Asset to enable/disable the Alpha Processing setting under Post Processing.",
                Error = false,
                buildTargetGroup = buildTargetGroup
            };
        }
#endif
    }
}
#endif
