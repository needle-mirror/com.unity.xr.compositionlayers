using System;
using UnityEditor.XR.CompositionLayers.Editor.ProjectValidation;
using UnityEngine.UIElements;

namespace Unity.XR.CompositionLayers.Editor
{
    /// <summary>
    /// The settings page's help box, and the button below it, that convert splash settings from an earlier version,
    /// matching the Project Validation rule. Delete this file with <see cref="SplashLogoMigration"/>.
    /// </summary>
    static class SplashLogoConvertHelpBox
    {
        internal const string k_Name = "splash-logo-convert";
        internal const string k_ButtonName = "convert-splash-screen-settings";

        /// <summary>
        /// Adds the help box and, below it, the Convert button while the asset has earlier splash settings.
        /// </summary>
        internal static void AddTo(VisualElement parent, CompositionLayersRuntimeSettings settings, Action onConverted)
        {
            if (!settings.HasEarlierSplashSettings)
                return;

            parent.Add(new HelpBox(SplashLogoMigration.k_UnconvertedMessage, HelpBoxMessageType.Warning)
            {
                name = k_Name,
            });
            parent.Add(new Button(() =>
            {
                SplashLogoMigration.Convert(settings);
                onConverted();
            })
            {
                name = k_ButtonName,
                text = SplashLogoMigration.k_ConvertButton,
            });
        }
    }
}
