using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    /// <summary>
    /// Specifies that a scene saved by 2.6.1, where every layer carries a <c>CompositionOutline</c> component, loads
    /// in the Editor with the component removed.
    /// </summary>
    class CompositionOutlineRemovalTests
    {
        const string k_TestFolder = "Assets/CompositionOutlineRemovalTests";
        const string k_ScenePath = k_TestFolder + "/LegacyOutline.unity";
        const string k_OutlineScriptPath = "Packages/com.unity.xr.compositionlayers/Runtime/CompositionOutline.cs";
        const string k_DocumentSeparator = "\n--- ";
        const long k_FirstOutlineFileId = 900000001;

        // 2.6.1 set HideFlags.HideInInspector on the outline when it was created.
        const string k_LegacyOutlineHideFlags = "2";

        static readonly Regex k_LayerOutlineLine =
            new(@"^(\s*)m_LayerOutline: \{fileID: 0\}$", RegexOptions.Multiline);
        static readonly Regex k_GameObjectReference =
            new(@"^\s*m_GameObject: \{fileID: (\d+)\}$", RegexOptions.Multiline);
        static readonly Regex k_ComponentListLine = new(@"^(\s*)m_Component:\n", RegexOptions.Multiline);

        SceneSetup[] m_PreviousSceneSetup;

        [SetUp]
        public void SetUp()
        {
            // The test edits the saved YAML to reproduce a 2.6.1 scene.
            if (EditorSettings.serializationMode != SerializationMode.ForceText)
                Assert.Ignore("Precondition: the project does not force text serialization.");

            m_PreviousSceneSetup = EditorSceneManager.GetSceneManagerSetup();
            AssetDatabase.DeleteAsset(k_TestFolder);
            AssetDatabase.CreateFolder("Assets", Path.GetFileName(k_TestFolder));
        }

        [TearDown]
        public void TearDown()
        {
            if (CanRestore(m_PreviousSceneSetup))
                EditorSceneManager.RestoreSceneManagerSetup(m_PreviousSceneSetup);
            else
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            AssetDatabase.DeleteAsset(k_TestFolder);
        }

        [UnityTest]
        public IEnumerator Scene_SavedWithOutlineIn261_OpensWithOutlineRemoved()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Layer", typeof(CompositionLayer));
            EditorSceneManager.SaveScene(scene, k_ScenePath);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var outlineScriptGuid = AssetDatabase.AssetPathToGUID(k_OutlineScriptPath);
            RewriteAsLegacyScene(k_ScenePath, outlineScriptGuid);

            scene = EditorSceneManager.OpenScene(k_ScenePath, OpenSceneMode.Single);
            yield return null;

            var layers = FindLayers(scene);
            Assert.IsNotEmpty(layers, "The scene has no CompositionLayer.");
            foreach (var layer in layers)
            {
                Assert.IsFalse(HasOutline(layer), $"{layer.name} still has its CompositionOutline component.");
            }

            Assert.IsTrue(scene.isDirty, "The scene is marked as modified so the user can save the removal.");
            EditorSceneManager.SaveScene(scene);
            StringAssert.DoesNotContain(outlineScriptGuid, File.ReadAllText(k_ScenePath));
        }

        // Gives every layer in the scene, including the Default Scene Layer, an outline as 2.6.1 did.
        static void RewriteAsLegacyScene(string scenePath, string outlineScriptGuid)
        {
            var documents = File.ReadAllText(scenePath).Split(k_DocumentSeparator);
            var outlineDocuments = new StringBuilder();
            var outlineFileId = k_FirstOutlineFileId;
            for (var i = 0; i < documents.Length; i++)
            {
                if (!k_LayerOutlineLine.IsMatch(documents[i]))
                    continue;

                var gameObjectFileId = k_GameObjectReference.Match(documents[i]).Groups[1].Value;
                documents[i] = k_LayerOutlineLine.Replace(
                    documents[i], $"$1m_LayerOutline: {{fileID: {outlineFileId}}}");
                AddComponentToGameObject(documents, gameObjectFileId, outlineFileId);
                outlineDocuments.Append(CreateOutlineDocument(outlineFileId, gameObjectFileId, outlineScriptGuid));
                outlineFileId++;
            }

            Assert.AreNotEqual(k_FirstOutlineFileId, outlineFileId, "Precondition: the scene has no layer.");
            File.WriteAllText(scenePath, string.Join(k_DocumentSeparator, documents) + outlineDocuments);
            AssetDatabase.ImportAsset(scenePath, ImportAssetOptions.ForceUpdate);
        }

        static void AddComponentToGameObject(string[] documents, string gameObjectFileId, long componentFileId)
        {
            var header = $"!u!1 &{gameObjectFileId}\n";
            for (var i = 0; i < documents.Length; i++)
            {
                if (!documents[i].StartsWith(header))
                    continue;

                documents[i] = k_ComponentListLine.Replace(documents[i],
                    $"$0$1- component: {{fileID: {componentFileId}}}\n");
                return;
            }

            Assert.Fail($"Precondition: the scene has no GameObject {gameObjectFileId}.");
        }

        static string CreateOutlineDocument(long outlineFileId, string gameObjectFileId, string outlineScriptGuid)
        {
            return $"--- !u!114 &{outlineFileId}\n" +
                "MonoBehaviour:\n" +
                $"  m_ObjectHideFlags: {k_LegacyOutlineHideFlags}\n" +
                "  m_CorrespondingSourceObject: {fileID: 0}\n" +
                "  m_PrefabInstance: {fileID: 0}\n" +
                "  m_PrefabAsset: {fileID: 0}\n" +
                $"  m_GameObject: {{fileID: {gameObjectFileId}}}\n" +
                "  m_Enabled: 1\n" +
                "  m_EditorHideFlags: 0\n" +
                $"  m_Script: {{fileID: 11500000, guid: {outlineScriptGuid}, type: 3}}\n" +
                "  m_Name: \n" +
                "  m_EditorClassIdentifier: \n";
        }

        static bool HasOutline(CompositionLayer layer)
        {
#pragma warning disable CS0618 // CompositionOutline stays obsolete with a warning until the next major version.
            return layer.TryGetComponent<CompositionOutline>(out _);
#pragma warning restore CS0618
        }

        static List<CompositionLayer> FindLayers(Scene scene)
        {
            var layers = new List<CompositionLayer>();
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.TryGetComponent<CompositionLayer>(out var layer))
                    layers.Add(layer);
            }

            return layers;
        }

        static bool CanRestore(SceneSetup[] sceneSetup)
        {
            if (sceneSetup.Length == 0)
                return false;

            foreach (var scene in sceneSetup)
            {
                if (string.IsNullOrEmpty(scene.path))
                    return false;
            }

            return true;
        }
    }
}
