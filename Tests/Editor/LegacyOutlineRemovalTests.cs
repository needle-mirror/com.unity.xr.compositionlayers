using System.Collections;
using NUnit.Framework;
using Unity.XR.CompositionLayers.Layers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    class LegacyOutlineRemovalTests
    {
        const string k_ScenePath = "Assets/LegacyOutlineRemovalTests.unity";
        const string k_LayerOutlineField = "m_LayerOutline";
        const string k_LayerName = "Layer";

        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AssetDatabase.DeleteAsset(k_ScenePath);
        }

        [UnityTest]
        public IEnumerator ReopeningSceneWithLegacyOutline_RemovesIt()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var gameObject = new GameObject(k_LayerName);
            var layer = gameObject.AddComponent<CompositionLayer>();
            layer.ChangeLayerDataType<QuadLayerData>();
#pragma warning disable CS0618 // CompositionOutline is obsolete; the test recreates a scene saved by an earlier version.
            var outline = gameObject.AddComponent<CompositionOutline>();
#pragma warning restore CS0618
            outline.hideFlags = HideFlags.HideInInspector;
            var serializedLayer = new SerializedObject(layer);
            serializedLayer.FindProperty(k_LayerOutlineField).objectReferenceValue = outline;
            serializedLayer.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(scene, k_ScenePath);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Reopen the scene the way the Test Runner restores the open scenes after a Play Mode run.
            EditorSceneManager.RestoreSceneManagerSetup(new[]
            {
                new SceneSetup { path = k_ScenePath, isLoaded = true, isActive = true },
            });

            var reopenedGameObject = GameObject.Find(k_LayerName);
            Assert.IsNotNull(reopenedGameObject);
            var reopenedLayer = reopenedGameObject.GetComponent<CompositionLayer>();
#pragma warning disable CS0618
            Assert.IsNotNull(reopenedLayer.GetComponent<CompositionOutline>());
#pragma warning restore CS0618

            yield return null;
            yield return null;

#pragma warning disable CS0618
            Assert.IsNull(reopenedLayer.GetComponent<CompositionOutline>());
#pragma warning restore CS0618
            Assert.IsNull(new SerializedObject(reopenedLayer).FindProperty(k_LayerOutlineField).objectReferenceValue);
        }
    }
}
