using NUnit.Framework;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    class RuntimeSettingsInspectorTests : RuntimeSettingsTestBase
    {
        const string k_SplashLogosPath = "m_SplashLogos";
        const string k_SplashDurationPath = "m_SplashDuration";
        const string k_BackgroundTypePath = "m_BackgroundType";
        const string k_SplashDurationLabel = "Splash Duration";
        const float k_SavedDuration = 6.5f;

        // An unused copy shows its settings read-only, laid out like the settings page.
        [TestCase(false)]
        [TestCase(true)]
        public void Inspector_UnusedAsset_ShowsSplashLikeTheSettingsPage(bool hasEarlierSettings)
        {
            var settings = CreateUnusedSettingsAsset();
            if (hasEarlierSettings)
                WriteEarlierDuration(settings, k_SavedDuration);

            var editor = UnityEditor.Editor.CreateEditor(settings);
            try
            {
                var root = editor.CreateInspectorGUI();

                Assert.IsNull(FindPropertyField(root, k_SplashLogosPath), "The Inspector shows the logo list.");
                var durationPath = hasEarlierSettings ? k_SplashDurationPath : k_FirstLogoDurationPath;
                var duration = FindPropertyField(root, durationPath);
                Assert.IsNotNull(duration, $"The Inspector has no field for {durationPath}.");
                Assert.AreEqual(k_SplashDurationLabel, duration.label);
                Assert.AreEqual(1, CountPropertyFields(root, k_BackgroundTypePath), "Background Type isn't shown once.");
            }
            finally
            {
                Object.DestroyImmediate(editor);
            }
        }

        // The project may pick a test asset as its settings, so inspect whichever one it doesn't use.
        CompositionLayersRuntimeSettings CreateUnusedSettingsAsset()
        {
            var first = CreateSettingsAsset(Locations.DefaultAssetPath);
            var second = CreateSettingsAsset(Locations.LegacyAssetPath);
            return first == RuntimeSettingsLookup.Current ? second : first;
        }

        static void WriteEarlierDuration(CompositionLayersRuntimeSettings settings, float duration)
        {
            var serialized = new SerializedObject(settings);
            serialized.FindProperty(k_SplashDurationPath).floatValue = duration;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(settings);
        }

        static PropertyField FindPropertyField(VisualElement root, string bindingPath)
        {
            foreach (var field in root.Query<PropertyField>().ToList())
            {
                if (field.bindingPath == bindingPath)
                    return field;
            }

            return null;
        }

        static int CountPropertyFields(VisualElement root, string bindingPath)
        {
            var count = 0;
            foreach (var field in root.Query<PropertyField>().ToList())
            {
                if (field.bindingPath == bindingPath)
                    count++;
            }

            return count;
        }
    }
}
