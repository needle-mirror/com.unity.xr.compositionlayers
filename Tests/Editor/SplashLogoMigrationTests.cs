using System;
using NUnit.Framework;
using Unity.XR.CompositionLayers.Editor;
using UnityEditor;
using UnityEditor.XR.CompositionLayers.Editor.ProjectValidation;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    class SplashLogoMigrationTests : RuntimeSettingsTestBase
    {
        const string k_PackageName = "com.unity.xr.compositionlayers";
        const string k_LogoPath = k_TestFolder + "/Logo.asset";
        const string k_EnableSplashScreenPath = "m_EnableSplashScreen";
        const string k_SplashImagePath = "m_SplashImage";
        const string k_SplashDurationPath = "m_SplashDuration";
        const string k_FadeInDurationPath = "m_FadeInDuration";
        const string k_FadeOutDurationPath = "m_FadeOutDuration";
        const float k_Duration = 6.5f;
        const float k_FadeInDuration = 4.5f;
        const float k_FadeOutDuration = 5.5f;
        const float k_NotSaved = -1.0f;

        SplashLogoMigration m_Migration;
        Object[] m_PreloadedAssets;
        Texture2D m_Logo;

        [SetUp]
        public void CreateMigration()
        {
            m_PreloadedAssets = Array.Empty<Object>();
            m_Migration = new SplashLogoMigration(new RuntimeSettingsValidation(
                Locations, () => m_PreloadedAssets, assets => m_PreloadedAssets = assets));
            CreateFoldersFor(k_LogoPath);
            m_Logo = new Texture2D(1, 1);
            AssetDatabase.CreateAsset(m_Logo, k_LogoPath);
        }

        [Test]
        public void NewAsset_IsConverted()
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);

            Assert.IsFalse(settings.HasEarlierSplashSettings);
        }

        [TestCase(true, k_Duration, k_FadeInDuration, k_FadeOutDuration)]
        [TestCase(false, k_Duration, k_FadeInDuration, k_FadeOutDuration)]
        [TestCase(true, k_NotSaved, k_NotSaved, k_NotSaved)]
        [TestCase(false, k_NotSaved, k_NotSaved, 0.0f)]
        public void EarlierVersionAsset_IsUnconverted(bool hasImage, float duration, float fadeIn, float fadeOut)
        {
            var settings = CreateEarlierVersionAsset(false, hasImage, duration, fadeIn, fadeOut);

            Assert.IsTrue(settings.HasEarlierSplashSettings);
        }

        // An asset saved before the durations existed, without a logo, plays the same splash as the default list.
        [Test]
        public void EarlierVersionAsset_NoImageOrDurations_IsConverted()
        {
            var settings = CreateEarlierVersionAsset(true, false, k_NotSaved, k_NotSaved, k_NotSaved);

            Assert.IsFalse(settings.HasEarlierSplashSettings);
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void Rule_UnconvertedAsset_WarnsWhetherSplashIsOnOrOff(bool splashEnabled, bool hasImage)
        {
            CreateEarlierVersionAsset(splashEnabled, hasImage, k_Duration, k_FadeInDuration, k_FadeOutDuration);
            var rule = SplashLogoMigration.CreateUnconvertedRule(m_Migration);

            Assert.IsFalse(rule.CheckPredicate());
            Assert.IsFalse(rule.Error);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Accessors_UnconvertedAsset_ReadEarlierSettings(bool hasImage)
        {
            var settings = CreateEarlierVersionAsset(true, hasImage, k_Duration, k_FadeInDuration, k_FadeOutDuration);

            Assert.IsTrue(settings.SplashScreenImage == (hasImage ? m_Logo : null));
            Assert.AreEqual(k_Duration, settings.SplashScreenDuration);
            Assert.AreEqual(k_FadeInDuration, settings.SplashScreenFadeInDuration);
            Assert.AreEqual(k_FadeOutDuration, settings.SplashScreenFadeOutDuration);
            AssertOneLogo(settings, hasImage ? m_Logo : null, k_Duration, k_FadeInDuration, k_FadeOutDuration);
        }

        // Converting must not change what the splash screen plays.
        [TestCase(k_Duration, k_FadeInDuration, k_FadeOutDuration)]
        [TestCase(k_NotSaved, k_NotSaved, k_NotSaved)]
        public void Convert_KeepsWhatTheSplashPlays(float duration, float fadeIn, float fadeOut)
        {
            var settings = CreateEarlierVersionAsset(true, true, duration, fadeIn, fadeOut);
            var image = settings.SplashScreenImage;
            var playedDuration = settings.SplashScreenDuration;
            var playedFadeIn = settings.SplashScreenFadeInDuration;
            var playedFadeOut = settings.SplashScreenFadeOutDuration;

            SplashLogoMigration.Convert(settings);

            Assert.IsFalse(settings.HasEarlierSplashSettings);
            Assert.IsTrue(settings.SplashScreenImage == image);
            Assert.AreEqual(playedDuration, settings.SplashScreenDuration);
            Assert.AreEqual(playedFadeIn, settings.SplashScreenFadeInDuration);
            Assert.AreEqual(playedFadeOut, settings.SplashScreenFadeOutDuration);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Rules_PassForConvertedOrMissingAsset(bool createAsset)
        {
            if (createAsset)
                SetSplashEnabled(CreateSettingsAsset(Locations.DefaultAssetPath), true);

            Assert.IsTrue(SplashLogoMigration.CreateUnconvertedRule(m_Migration).CheckPredicate());
        }

        // The settings page and the player find an asset left in Resources, so the rule has to find it too.
        [Test]
        public void Rule_UnconvertedAssetInResources_FailsAndFixConvertsIt()
        {
            var settings = CreateSettingsAsset(Locations.LegacyAssetPath);
            WriteEarlierVersionFields(settings, true, true, k_Duration, k_FadeInDuration, k_FadeOutDuration);
            var rule = SplashLogoMigration.CreateUnconvertedRule(m_Migration);

            Assert.IsFalse(rule.CheckPredicate());
            rule.FixIt();
            Assert.IsFalse(settings.HasEarlierSplashSettings);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Fix_ConvertsToOneLogoAndClearsOldFields(bool hasImage)
        {
            var settings = CreateEarlierVersionAsset(true, hasImage, k_Duration, k_FadeInDuration, k_FadeOutDuration);

            SplashLogoMigration.CreateUnconvertedRule(m_Migration).FixIt();

            AssertOneLogo(settings, hasImage ? m_Logo : null, k_Duration, k_FadeInDuration, k_FadeOutDuration);
            var serialized = new SerializedObject(settings);
            Assert.IsNull(serialized.FindProperty(k_SplashImagePath).objectReferenceValue);
            Assert.AreEqual(k_NotSaved, serialized.FindProperty(k_SplashDurationPath).floatValue);
            Assert.AreEqual(k_NotSaved, serialized.FindProperty(k_FadeInDurationPath).floatValue);
            Assert.AreEqual(k_NotSaved, serialized.FindProperty(k_FadeOutDurationPath).floatValue);
            Assert.IsFalse(settings.HasEarlierSplashSettings);
            Assert.IsFalse(EditorUtility.IsDirty(settings), "The converted asset wasn't saved.");
        }

        [Test]
        public void Fix_UnsavedDurations_GetEarlierVersionDefaults()
        {
            var settings = CreateEarlierVersionAsset(true, true, k_NotSaved, k_NotSaved, k_NotSaved);

            SplashLogoMigration.Convert(settings);

            Assert.IsFalse(settings.HasEarlierSplashSettings);
            AssertOneLogo(
                settings,
                m_Logo,
                CompositionLayersRuntimeSettings.k_InitialLogoDuration,
                CompositionLayersRuntimeSettings.k_InitialLogoFadeInDuration,
                CompositionLayersRuntimeSettings.k_InitialLogoFadeOutDuration);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Build_UnconvertedAsset_Passes(bool splashEnabled)
        {
            var settings = SetUpSettings();
            WriteEarlierVersionFields(settings, splashEnabled, true, k_Duration, k_FadeInDuration, k_FadeOutDuration);

            RuntimeSettingsBuildProcessor.Validate(Locations, m_PreloadedAssets);

            LogAssert.NoUnexpectedReceived();
        }

        // The next major release requires the conversion. The rule becomes an error, and builds with the splash screen
        // on fail for an unconverted asset. A later release deletes the hidden fields, the migration and this test.
        [Test]
        public void Migration_IsRequiredBeforeVersion8()
        {
            var version = PackageInfo.FindForPackageName(k_PackageName).version;
            var major = int.Parse(version.Substring(0, version.IndexOf('.')));

            Assert.Less(major, 8, "Make the splash logo conversion required before releasing 8.0 (XR-12494).");
        }

        CompositionLayersRuntimeSettings CreateEarlierVersionAsset(
            bool splashEnabled, bool hasImage, float duration, float fadeIn, float fadeOut)
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);
            WriteEarlierVersionFields(settings, splashEnabled, hasImage, duration, fadeIn, fadeOut);
            return settings;
        }

        void WriteEarlierVersionFields(
            CompositionLayersRuntimeSettings settings,
            bool splashEnabled,
            bool hasImage,
            float duration,
            float fadeIn,
            float fadeOut)
        {
            var serialized = new SerializedObject(settings);
            serialized.FindProperty(k_EnableSplashScreenPath).boolValue = splashEnabled;
            serialized.FindProperty(k_SplashImagePath).objectReferenceValue = hasImage ? m_Logo : null;
            serialized.FindProperty(k_SplashDurationPath).floatValue = duration;
            serialized.FindProperty(k_FadeInDurationPath).floatValue = fadeIn;
            serialized.FindProperty(k_FadeOutDurationPath).floatValue = fadeOut;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(settings);
        }

        CompositionLayersRuntimeSettings SetUpSettings()
        {
            RuntimeSettingsSetup.SetUp(Locations, m_PreloadedAssets, out var settings, out var preloadedAssets);
            m_PreloadedAssets = preloadedAssets;
            return settings;
        }

        static void SetSplashEnabled(CompositionLayersRuntimeSettings settings, bool enabled)
        {
            var serialized = new SerializedObject(settings);
            serialized.FindProperty(k_EnableSplashScreenPath).boolValue = enabled;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(settings);
        }

        static void AssertOneLogo(
            CompositionLayersRuntimeSettings settings, Texture texture, float duration, float fadeIn, float fadeOut)
        {
            var logos = settings.SplashLogos;
            Assert.AreEqual(1, logos.Count);
            Assert.IsTrue(logos[0].Texture == texture, $"Expected texture {texture}, got {logos[0].Texture}.");
            Assert.AreEqual(duration, logos[0].Duration);
            Assert.AreEqual(fadeIn, logos[0].FadeInDuration);
            Assert.AreEqual(fadeOut, logos[0].FadeOutDuration);
        }
    }
}
