using System;
using System.Collections;
using NUnit.Framework;
using Unity.XR.CompositionLayers.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEditor.XR.CompositionLayers.Editor.ProjectValidation;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    class RuntimeSettingsPageTests : RuntimeSettingsTestBase
    {
        const int k_BindingFrames = 3;

        // Bindings poll for changes made outside the page, so give them several updates.
        const int k_ExternalChangeFrames = 30;
        const int k_ConditionFrames = 600;
        const string k_EnableSplashScreenPath = "m_EnableSplashScreen";
        const string k_EmulationInStandalonePath = "m_EmulationInStandalone";
        const string k_BackgroundTypePath = "m_BackgroundType";
        const string k_SplashDurationPath = "m_SplashDuration";
        const string k_CreateCase = "create";
        const string k_MigrateCase = "migrate";
        const string k_SetUpCase = "set up";
        const string k_SplashFolder = k_TestFolder + "/Splash";
        const string k_OtherScenePath = k_TestFolder + "/Other.unity";
        const float k_SavedDuration = 6.5f;
        const float k_EditedDuration = 4.5f;

        EditorWindow m_Window;
        CompositionLayersSettingsProvider m_Provider;
        EditorBuildSettingsScene[] m_BuildScenes;
        Object[] m_PreloadedAssets;

        [SetUp]
        public void CreateProjectLists()
        {
            m_BuildScenes = new[] { new EditorBuildSettingsScene(k_OtherScenePath, true) };
            m_PreloadedAssets = Array.Empty<Object>();
        }

        [TearDown]
        public void ClosePage()
        {
            m_Provider?.OnDeactivate();
            m_Provider = null;
            if (m_Window != null)
                m_Window.Close();
        }

        [UnityTest]
        public IEnumerator Page_SetUpButton_SetsUp([Values(k_CreateCase, k_MigrateCase, k_SetUpCase)] string setUpCase)
        {
            if (setUpCase == k_MigrateCase)
                CreateSettingsAsset(Locations.LegacyAssetPath);
            else if (setUpCase == k_SetUpCase)
                CreateSettingsAsset(Locations.DefaultAssetPath);

            var filesBefore = GetFilesInTestFolder();
            var root = OpenPage();
            yield return WaitForBinding();

            CollectionAssert.AreEquivalent(filesBefore, GetFilesInTestFolder(), "Opening the page changed files.");
            CollectionAssert.IsEmpty(m_PreloadedAssets, "Opening the page changed Preloaded Assets.");
            ClickButton(root, CompositionLayersSettingsProvider.k_SetUpButtonName);
            yield return WaitForBinding();

            Assert.IsTrue(RuntimeSettingsSetup.IsSetUp(Locations, m_PreloadedAssets), "The project isn't set up.");
            Assert.IsNull(GetSetupError(root));
            Assert.IsNull(root.Q<Button>(CompositionLayersSettingsProvider.k_SetUpButtonName));
        }

        [UnityTest]
        public IEnumerator Page_NewAndOldAssets_EditsNewAsset()
        {
            var oldSettings = CreateSettingsAsset(Locations.LegacyAssetPath);
            var newSettings = CreateSettingsAsset(Locations.DefaultAssetPath);
            var root = OpenPage();
            yield return WaitForBinding();

            var toggle = FindPropertyField(root, k_EmulationInStandalonePath)?.Q<Toggle>();
            Assert.IsNotNull(toggle, "The page has no Emulation In Standalone toggle.");
            toggle.value = true;
            yield return WaitForBinding();

            Assert.IsTrue(new SerializedObject(newSettings).FindProperty(k_EmulationInStandalonePath).boolValue);
            Assert.IsFalse(new SerializedObject(oldSettings).FindProperty(k_EmulationInStandalonePath).boolValue);
        }

        [UnityTest]
        public IEnumerator Page_EnablingSplash_EditsAssetAndBuildScenes()
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);
            var root = OpenPage();
            yield return WaitForBinding();

            var toggle = root.Q<Toggle>(CompositionLayersSettingsProvider.k_EnableSplashToggleName);
            Assert.IsNotNull(toggle, "The page has no Enable Splash Screen toggle.");
            toggle.value = true;
            yield return WaitForBinding();

            Assert.IsTrue(new SerializedObject(settings).FindProperty(k_EnableSplashScreenPath).boolValue);
            var splashScenePath = SplashSceneSetup.GetScenePath(k_SplashFolder);
            CollectionAssert.AreEqual(new[] { splashScenePath, k_OtherScenePath }, GetScenePaths(m_BuildScenes));
            Assert.IsTrue(AssetDatabase.AssetPathExists(splashScenePath));
        }

        [UnityTest]
        public IEnumerator Page_UnconvertedSplash_ConvertButtonConverts()
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);
            var serialized = new SerializedObject(settings);
            serialized.FindProperty(k_EnableSplashScreenPath).boolValue = true;
            serialized.FindProperty(k_SplashDurationPath).floatValue = k_SavedDuration;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var root = OpenPage();
            yield return WaitForBinding();

            Assert.IsNotNull(root.Q<HelpBox>(SplashLogoConvertHelpBox.k_Name), "The page has no Convert help box.");
            AssertShowsEarlierDuration(root);
            ClickButton(root, SplashLogoConvertHelpBox.k_ButtonName);
            yield return WaitForBinding();

            Assert.AreEqual(k_SavedDuration, settings.SplashLogos[0].Duration);
            Assert.IsNull(root.Q<HelpBox>(SplashLogoConvertHelpBox.k_Name));
            AssertShowsFirstLogoDuration(root);
        }

        // Fix in Project Validation, Undo or a version control revert changes the asset while the page is open.
        [UnityTest]
        public IEnumerator Page_ConvertedOutsideThePage_UpdatesConvertHelpBox()
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);
            var serialized = new SerializedObject(settings);
            serialized.FindProperty(k_EnableSplashScreenPath).boolValue = true;
            serialized.FindProperty(k_SplashDurationPath).floatValue = k_SavedDuration;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var root = OpenPage();
            yield return WaitForBinding();

            SplashLogoMigration.Convert(settings);
            yield return WaitUntil(() => root.Q<HelpBox>(SplashLogoConvertHelpBox.k_Name) == null);

            Assert.IsNull(root.Q<HelpBox>(SplashLogoConvertHelpBox.k_Name), "The Convert help box stayed.");
            AssertShowsFirstLogoDuration(root);

            yield return WaitForBinding();
            serialized.Update();
            serialized.FindProperty(k_SplashDurationPath).floatValue = k_SavedDuration;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            yield return WaitUntil(() => root.Q<HelpBox>(SplashLogoConvertHelpBox.k_Name) != null);

            Assert.IsNotNull(root.Q<HelpBox>(SplashLogoConvertHelpBox.k_Name), "The Convert help box didn't return.");
            AssertShowsEarlierDuration(root);
        }

        // Rebuilding the page would take the field away while the user types or drags the value.
        [UnityTest]
        public IEnumerator Page_EditingEarlierDuration_KeepsTheField()
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);
            var serialized = new SerializedObject(settings);
            serialized.FindProperty(k_EnableSplashScreenPath).boolValue = true;
            serialized.FindProperty(k_SplashDurationPath).floatValue = k_SavedDuration;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var root = OpenPage();
            yield return WaitForBinding();
            var field = FindPropertyField(root, k_SplashDurationPath);

            serialized.Update();
            serialized.FindProperty(k_SplashDurationPath).floatValue = k_EditedDuration;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            yield return WaitUntil(() =>
                FindPropertyField(root, k_SplashDurationPath)?.Q<FloatField>()?.value == k_EditedDuration);

            Assert.AreEqual(k_EditedDuration, FindPropertyField(root, k_SplashDurationPath)?.Q<FloatField>()?.value,
                "The page doesn't show the edited Splash Duration.");
            Assert.AreSame(field, FindPropertyField(root, k_SplashDurationPath),
                "Editing the duration rebuilt the page.");
        }

        [UnityTest]
        public IEnumerator Page_PassthroughBackground_ShowsMetaHelpBoxOnlyWithMetaOpenXR()
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);
            var serialized = new SerializedObject(settings);
            serialized.FindProperty(k_EnableSplashScreenPath).boolValue = true;
            serialized.FindProperty(k_BackgroundTypePath).intValue =
                (int)CompositionLayersRuntimeSettings.SplashBackgroundType.Passthrough;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var root = OpenPage();
            yield return WaitForBinding();

            var helpBox = root.Q<HelpBox>(CompositionLayersSettingsProvider.k_MetaPassthroughHelpBoxName);
#if XR_META_OPENXR
            Assert.IsNotNull(helpBox, "The page has no Meta passthrough help box.");
            Assert.AreEqual(DisplayStyle.Flex, helpBox.style.display.value);
            Assert.AreEqual(CompositionLayersSettingsProvider.k_OpenDocumentationTooltip, helpBox.Q<Image>()?.tooltip,
                "The Meta passthrough help box has no help icon.");
#else
            Assert.IsNull(helpBox, "The page shows the Meta passthrough help box without Meta OpenXR.");
#endif
        }

        // Undo or a version control revert changes the asset without the user toggling the page.
        [UnityTest]
        public IEnumerator Page_SplashChangedOutsideThePage_LeavesBuildScenes()
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);
            OpenPage();
            yield return WaitForBinding();

            var serialized = new SerializedObject(settings);
            serialized.FindProperty(k_EnableSplashScreenPath).boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            yield return WaitForExternalChange();

            CollectionAssert.AreEqual(new[] { k_OtherScenePath }, GetScenePaths(m_BuildScenes));
            Assert.IsFalse(AssetDatabase.IsValidFolder(k_SplashFolder));
        }

        VisualElement OpenPage()
        {
            m_Window = EditorWindow.CreateInstance<EditorWindow>();
            m_Window.Show();
            var splashScenes = new SplashSceneTarget(
                k_SplashFolder, () => m_BuildScenes, scenes => m_BuildScenes = scenes);
            m_Provider = new CompositionLayersSettingsProvider(
                Locations, () => m_PreloadedAssets, assets => m_PreloadedAssets = assets, splashScenes);
            var root = new VisualElement();
            m_Window.rootVisualElement.Add(root);
            m_Provider.OnActivate("", root);
            return root;
        }

        static void ClickButton(VisualElement root, string buttonName)
        {
            var button = root.Q<Button>(buttonName);
            Assert.IsNotNull(button, $"The page has no {buttonName} button.");
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        static HelpBox GetSetupError(VisualElement root)
        {
            return root.Q<HelpBox>(CompositionLayersSettingsProvider.k_SetupErrorName);
        }

        static IEnumerator WaitForBinding()
        {
            for (var i = 0; i < k_BindingFrames; i++)
            {
                yield return null;
            }
        }

        // Polled bindings notice an outside change after a time, not a frame count.
        static IEnumerator WaitUntil(Func<bool> condition)
        {
            for (var i = 0; i < k_ConditionFrames && !condition(); i++)
            {
                yield return null;
            }
        }

        static IEnumerator WaitForExternalChange()
        {
            for (var i = 0; i < k_ExternalChangeFrames; i++)
            {
                yield return null;
            }
        }

        static string[] GetScenePaths(EditorBuildSettingsScene[] scenes)
        {
            var paths = new string[scenes.Length];
            for (var i = 0; i < scenes.Length; i++)
            {
                paths[i] = scenes[i].path;
            }

            return paths;
        }

        // The splash screen plays the earlier duration until the asset is converted, so the page edits it.
        static void AssertShowsEarlierDuration(VisualElement root)
        {
            var earlierField = FindPropertyField(root, k_SplashDurationPath);
            Assert.IsNotNull(earlierField, "The page doesn't show the saved Splash Duration.");
            Assert.IsTrue(earlierField.enabledSelf, "The saved Splash Duration is read-only before converting.");
            Assert.IsNull(FindPropertyField(root, k_FirstLogoDurationPath), "The page shows the logo list's duration.");
        }

        static void AssertShowsFirstLogoDuration(VisualElement root)
        {
            var logoField = FindPropertyField(root, k_FirstLogoDurationPath);
            Assert.IsNotNull(logoField, "The page has no Splash Duration after converting.");
            Assert.IsTrue(logoField.enabledSelf, "Splash Duration is read-only after converting.");
            Assert.IsNull(FindPropertyField(root, k_SplashDurationPath), "The page still shows the saved duration.");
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
    }
}
