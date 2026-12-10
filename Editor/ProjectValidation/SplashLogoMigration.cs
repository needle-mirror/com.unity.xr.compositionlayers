using Unity.XR.CompositionLayers;
using Unity.XR.CompositionLayers.Editor;

namespace UnityEditor.XR.CompositionLayers.Editor.ProjectValidation
{
    /// <summary>
    /// Converts the single splash image and timing that a settings asset from an earlier version keeps in hidden
    /// fields into the splash logo list. The splash screen plays the hidden fields until then. Make the conversion
    /// required in the next major release, and delete this file with the hidden fields in a later one.
    /// </summary>
    class SplashLogoMigration
    {
        internal const string k_ConvertButton = "Convert Splash Screen Settings";

        internal const string k_UnconvertedMessage = "The splash screen settings in " +
            RuntimeSettingsMessages.k_AssetFileName + " use a format that is deprecated as of Composition Layers " +
            "7.0.0-pre.2 and need to be converted to the new format.";

        const string k_UpgradeGuideUrl = "https://docs.unity3d.com/Packages/com.unity.xr.compositionlayers@7.0/" +
            "manual/upgrade-guide-7.0.html#splash-logos";

        const string k_SplashLogosPath = "m_SplashLogos";
        const string k_LogoTextureName = "m_Texture";
        const string k_LogoDurationName = "m_Duration";
        const string k_LogoFadeInDurationName = "m_FadeInDuration";
        const string k_LogoFadeOutDurationName = "m_FadeOutDuration";

        /// <summary>
        /// Each splash logo field and the hidden field that held its value in an earlier version, in display order.
        /// </summary>
        internal static readonly (string logoField, string earlierField)[] k_EarlierFields =
        {
            (k_LogoTextureName, "m_SplashImage"),
            (k_LogoDurationName, "m_SplashDuration"),
            (k_LogoFadeInDurationName, "m_FadeInDuration"),
            (k_LogoFadeOutDurationName, "m_FadeOutDuration"),
        };

        readonly RuntimeSettingsValidation m_Validation;

        // Shares the setup rules' search, so the rule finds the same asset as the settings page and the player.
        internal SplashLogoMigration(RuntimeSettingsValidation validation)
        {
            m_Validation = validation;
        }

        internal static CompositionLayerValidationRule CreateUnconvertedRule(SplashLogoMigration migration)
        {
            return new CompositionLayerValidationRule
            {
                Message = k_UnconvertedMessage,
                CheckPredicate = () => !migration.TryFindSettings(out var settings)
                    || !settings.HasEarlierSplashSettings,
                FixIt = migration.ConvertFoundSettings,
                FixItAutomatic = true,
                FixItMessage = $"Same as {k_ConvertButton} on the Composition Layers settings page.",
                HelpLink = k_UpgradeGuideUrl,
                Error = false,
                requiresActiveManager = false,
            };
        }

        /// <summary>
        /// The hidden field that held a splash logo field's value in an earlier version.
        /// </summary>
        internal static string GetEarlierField(string logoField)
        {
            foreach (var (field, earlierField) in k_EarlierFields)
            {
                if (field == logoField)
                    return earlierField;
            }

            return null;
        }

        /// <summary>
        /// Replaces the logo list with the logo the splash screen already plays from the hidden fields, clears them
        /// and saves the asset.
        /// </summary>
        internal static void Convert(CompositionLayersRuntimeSettings settings)
        {
            if (!settings.HasEarlierSplashSettings)
                return;

            var earlierLogo = settings.EarlierSplashLogo;
            var serialized = new SerializedObject(settings);
            var logos = serialized.FindProperty(k_SplashLogosPath);
            logos.arraySize = 1;
            var logo = logos.GetArrayElementAtIndex(0);
            logo.FindPropertyRelative(k_LogoTextureName).objectReferenceValue = earlierLogo.Texture;
            logo.FindPropertyRelative(k_LogoDurationName).floatValue = earlierLogo.Duration;
            logo.FindPropertyRelative(k_LogoFadeInDurationName).floatValue = earlierLogo.FadeInDuration;
            logo.FindPropertyRelative(k_LogoFadeOutDurationName).floatValue = earlierLogo.FadeOutDuration;

            foreach (var (_, earlierField) in k_EarlierFields)
            {
                var property = serialized.FindProperty(earlierField);
                if (property.propertyType == SerializedPropertyType.ObjectReference)
                    property.objectReferenceValue = null;
                else
                    property.floatValue = CompositionLayersRuntimeSettings.k_NoEarlierSplashDuration;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(settings);
        }

        bool TryFindSettings(out CompositionLayersRuntimeSettings settings)
        {
            return m_Validation.TryFindAsset(out settings);
        }

        void ConvertFoundSettings()
        {
            if (TryFindSettings(out var settings))
                Convert(settings);
        }
    }
}
