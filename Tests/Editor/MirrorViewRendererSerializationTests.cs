using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Unity.XR.CompositionLayers.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

using UnityObject = UnityEngine.Object;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    /// <summary>
    /// Specifies that scenes and prefabs saved by 2.x, which store <see cref="MirrorViewRenderer.AlphaBlendMode"/>
    /// under the <c>AlphaMode</c> key, load the value and save it under the current key from then on.
    /// </summary>
    class MirrorViewRendererSerializationTests
    {
        const string k_TestFolder = "Assets/MirrorViewRendererSerializationTests";
        const string k_PrefabPath = k_TestFolder + "/MirrorViewRenderer.prefab";
        const string k_ScenePath = k_TestFolder + "/MirrorViewRenderer.unity";
        const string k_LegacyKey = "AlphaMode";
        const string k_CurrentKey = "m_AlphaBlendMode";
        const ImageFilters.AlphaMode k_SavedAlphaMode = ImageFilters.AlphaMode.Premultiply;

        static readonly Regex k_SavedAlphaModeLine =
            new($@"^(\s*)(?:{k_LegacyKey}|{k_CurrentKey}): \d+$", RegexOptions.Multiline);

        SceneSetup[] m_PreviousSceneSetup;

        [SetUp]
        public void SetUp()
        {
            // The tests edit the saved YAML to reproduce a 2.x file.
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

            AssetDatabase.DeleteAsset(k_TestFolder);
        }

        [Test]
        public void Prefab_SavedWithLegacyKey_LoadsValueAndResavesUnderCurrentKey()
        {
            var gameObject = CreateMirrorViewRendererGameObject();
            PrefabUtility.SaveAsPrefabAsset(gameObject, k_PrefabPath);
            UnityObject.DestroyImmediate(gameObject);
            RewriteAsLegacyFile(k_PrefabPath);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(k_PrefabPath);

            Assert.AreEqual(k_SavedAlphaMode, prefab.GetComponent<MirrorViewRenderer>().AlphaBlendMode);
            AssetDatabase.ForceReserializeAssets(new[] { k_PrefabPath });
            AssertSavedUnderCurrentKey(k_PrefabPath);
        }

        [Test]
        public void Scene_SavedWithLegacyKey_LoadsValueAndResavesUnderCurrentKey()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateMirrorViewRendererGameObject();
            EditorSceneManager.SaveScene(scene, k_ScenePath);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RewriteAsLegacyFile(k_ScenePath);

            scene = EditorSceneManager.OpenScene(k_ScenePath, OpenSceneMode.Single);
            var mirrorViewRenderer = FindMirrorViewRenderer(scene);

            Assert.AreEqual(k_SavedAlphaMode, mirrorViewRenderer.AlphaBlendMode);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AssetDatabase.ForceReserializeAssets(new[] { k_ScenePath });
            AssertSavedUnderCurrentKey(k_ScenePath);
        }

        static GameObject CreateMirrorViewRendererGameObject()
        {
            var gameObject = new GameObject("Mirror View Renderer", typeof(Camera));
            gameObject.AddComponent<MirrorViewRenderer>();
            return gameObject;
        }

        static void RewriteAsLegacyFile(string assetPath)
        {
            var text = File.ReadAllText(assetPath);
            Assert.AreEqual(1, k_SavedAlphaModeLine.Matches(text).Count, "Precondition: no single alpha mode entry.");

            var legacyText = k_SavedAlphaModeLine.Replace(text, $"$1{k_LegacyKey}: {(int)k_SavedAlphaMode}");
            File.WriteAllText(assetPath, legacyText);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        }

        static void AssertSavedUnderCurrentKey(string assetPath)
        {
            var text = File.ReadAllText(assetPath);
            StringAssert.Contains($"{k_CurrentKey}: {(int)k_SavedAlphaMode}", text);
            Assert.IsFalse(Regex.IsMatch(text, $@"^\s*{k_LegacyKey}:", RegexOptions.Multiline),
                "The legacy key was saved again.");
        }

        static MirrorViewRenderer FindMirrorViewRenderer(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.TryGetComponent<MirrorViewRenderer>(out var mirrorViewRenderer))
                    return mirrorViewRenderer;
            }

            Assert.Fail("The scene has no MirrorViewRenderer.");
            return null;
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
