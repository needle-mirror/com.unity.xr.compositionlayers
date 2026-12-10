using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    class SplashLogoTests : RuntimeSettingsTestBase
    {
        const string k_LogoPath = k_TestFolder + "/Logo.asset";
        const string k_SplashLogosPath = "m_SplashLogos";
        const float k_Duration = 6.5f;
        const float k_FadeInDuration = 4.5f;
        const float k_FadeOutDuration = 5.5f;
        const BindingFlags k_PublicMembers = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;

        static readonly string[] k_SplashGetters =
        {
            "PassthroughSplashScreenEnabled", "EnableSplashScreen", "SplashImage", "BackgroundType",
            "BackgroundColor", "SplashDuration", "FadeInDuration", "FadeOutDuration", "FollowSpeed", "FollowDistance",
            "LockToHorizon", "LayerType", "QuadLayerData", "CylinderLayerData",
        };

        Texture2D m_Logo;

        [SetUp]
        public void CreateLogo()
        {
            CreateFoldersFor(k_LogoPath);
            m_Logo = new Texture2D(1, 1);
            AssetDatabase.CreateAsset(m_Logo, k_LogoPath);
        }

        [TestCaseSource(nameof(k_SplashGetters))]
        public void SplashGetter_IsObsoleteError(string getterName)
        {
            var getter = typeof(CompositionLayersRuntimeSettings).GetProperty(getterName, k_PublicMembers);
            var obsolete = getter?.GetCustomAttribute<ObsoleteAttribute>();

            Assert.IsNotNull(obsolete, $"{getterName} isn't obsolete.");
            Assert.IsTrue(obsolete.IsError);
            StringAssert.Contains("no replacement", obsolete.Message);
        }

        [Test]
        public void SplashGetters_ReadFirstLogo()
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);
            var serialized = new SerializedObject(settings);
            var logos = serialized.FindProperty(k_SplashLogosPath);
            logos.arraySize = 2;
            WriteLogo(logos.GetArrayElementAtIndex(0), m_Logo, k_Duration, k_FadeInDuration, k_FadeOutDuration);
            WriteLogo(logos.GetArrayElementAtIndex(1), null, 1.0f, 1.0f, 1.0f);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Assert.AreSame(m_Logo, GetPublicValue(settings, "SplashImage"));
            Assert.AreEqual(k_Duration, GetPublicValue(settings, "SplashDuration"));
            Assert.AreEqual(k_FadeInDuration, GetPublicValue(settings, "FadeInDuration"));
            Assert.AreEqual(k_FadeOutDuration, GetPublicValue(settings, "FadeOutDuration"));
        }

        [Test]
        public void SplashGetters_EmptyList_ReturnNullAndZero()
        {
            var settings = CreateSettingsAsset(Locations.DefaultAssetPath);
            var serialized = new SerializedObject(settings);
            serialized.FindProperty(k_SplashLogosPath).arraySize = 0;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Assert.IsNull(GetPublicValue(settings, "SplashImage"));
            Assert.AreEqual(0.0f, GetPublicValue(settings, "SplashDuration"));
            Assert.AreEqual(0.0f, GetPublicValue(settings, "FadeInDuration"));
            Assert.AreEqual(0.0f, GetPublicValue(settings, "FadeOutDuration"));
        }

        [Test]
        public void SplashLogo_ClampsNegativeValues()
        {
            var logo = new CompositionLayersRuntimeSettings.SplashLogo(null, -1.0f, -2.0f, -3.0f);

            Assert.AreEqual(0.0f, logo.Duration);
            Assert.AreEqual(0.0f, logo.FadeInDuration);
            Assert.AreEqual(0.0f, logo.FadeOutDuration);
        }

        static void WriteLogo(SerializedProperty logo, Texture texture, float duration, float fadeIn, float fadeOut)
        {
            logo.FindPropertyRelative("m_Texture").objectReferenceValue = texture;
            logo.FindPropertyRelative("m_Duration").floatValue = duration;
            logo.FindPropertyRelative("m_FadeInDuration").floatValue = fadeIn;
            logo.FindPropertyRelative("m_FadeOutDuration").floatValue = fadeOut;
        }

        static object GetPublicValue(CompositionLayersRuntimeSettings settings, string getterName)
        {
            return typeof(CompositionLayersRuntimeSettings).GetProperty(getterName, k_PublicMembers)
                .GetValue(settings);
        }
    }
}
