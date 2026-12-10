using NUnit.Framework;
using Unity.XR.CompositionLayers.Emulation;
using UnityEditor;
using UnityEngine;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    class RuntimeSettingsReadersTests : RuntimeSettingsTestBase
    {
        CompositionLayersRuntimeSettings m_Override;

        [SetUp]
        public void CreateOverride()
        {
            m_Override = ScriptableObject.CreateInstance<CompositionLayersRuntimeSettings>();
            RuntimeSettingsLookup.Override = m_Override;
        }

        [TearDown]
        public void DestroyOverride()
        {
            RuntimeSettingsLookup.Override = null;
            Object.DestroyImmediate(m_Override);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void EmulationGate_ReadsLookup(bool emulationInStandalone)
        {
            var serialized = new SerializedObject(m_Override);
            serialized.FindProperty("m_EmulationInStandalone").boolValue = emulationInStandalone;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Assert.AreEqual(emulationInStandalone, EmulatedCompositionLayerUtils.IsEmulationInStandaloneEnabled);
        }
    }
}
