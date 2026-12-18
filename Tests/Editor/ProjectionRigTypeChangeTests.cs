using NUnit.Framework;
using Unity.XR.CompositionLayers.Emulation;
using Unity.XR.CompositionLayers.Extensions;
using Unity.XR.CompositionLayers.Layers;
using Unity.XR.CompositionLayers.Layers.Editor;
using UnityEditor;
using UnityEngine;

using UnityObject = UnityEngine.Object;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    /// <summary>
    /// Specifies that changing a projection rig to another layer type removes its cameras, with undo (UUM-160120).
    /// </summary>
    class ProjectionRigTypeChangeTests : CompositionLayerManagerTestBase
    {
        // ProjectionEyeRigUtil assigns the rig a user layer named after it; any non-default layer stands in for that.
        const int k_RigGameObjectLayer = 8;
        const HideFlags k_HiddenTexturesExtension = HideFlags.HideInInspector | HideFlags.HideInHierarchy;

        Camera m_MainCamera;

        protected override void Setup()
        {
            base.Setup();
            m_MainCamera = new GameObject("Main Camera").AddComponent<Camera>();
            m_MainCamera.tag = "MainCamera";
        }

        protected override void Teardown()
        {
            UnityObject.DestroyImmediate(m_MainCamera.gameObject);
            base.Teardown();
        }

        // Drives the emulated layer directly, because an open Editor that is not the active application skips the
        // edit mode player loop, so waiting for frames would never reach emulation in agent runs.
        [Test]
        public void RigTypeChange_RemovesRigCameras([Values] bool emulated)
        {
            var layer = CreateRigFromMenu();
            var otherChild = new GameObject("Other Child");
            otherChild.transform.SetParent(layer.transform, false);
            var (leftCamera, rightCamera) = GetChildCameras(layer);
            var emulatedLayer = emulated ? CreateEmulatedLayer(layer) : null;
            if (emulated)
                Assert.IsTrue(leftCamera.targetTexture, "Precondition: the rig is not being emulated.");

            Undo.IncrementCurrentGroup();
            layer.ChangeLayerDataType<QuadLayerData>();
            emulatedLayer?.ModifyLayer();
            emulatedLayer?.Dispose();

            var texturesExtension = layer.GetComponent<TexturesExtension>();
            Assert.IsFalse(leftCamera, "The Left Camera was not removed.");
            Assert.IsFalse(rightCamera, "The Right Camera was not removed.");
            Assert.IsTrue(otherChild, "A child that is not a rig camera was removed.");
            Assert.AreEqual(HideFlags.None, texturesExtension.hideFlags);
            Assert.IsNull(texturesExtension.LeftTexture);
            Assert.IsNull(texturesExtension.RightTexture);
            Assert.AreEqual(0, layer.gameObject.layer);
        }

        [Test]
        public void RigTypeChange_Undo_RestoresRig()
        {
            var layer = CreateRigFromMenu();
            Undo.IncrementCurrentGroup();
            layer.ChangeLayerDataType<QuadLayerData>();
            Undo.FlushUndoRecordObjects();
            Assert.IsEmpty(layer.GetComponentsInChildren<Camera>(true), "Precondition: cameras kept.");
            Assert.AreEqual(0, layer.gameObject.layer, "Precondition: the type change kept the rig's layer.");

            Undo.PerformUndo();

            Assert.IsInstanceOf<ProjectionLayerRigData>(layer.LayerData, "Undo did not restore the rig layer type.");
            GetChildCameras(layer);
            Assert.AreEqual(k_HiddenTexturesExtension, layer.GetComponent<TexturesExtension>().hideFlags);
            Assert.AreEqual(k_RigGameObjectLayer, layer.gameObject.layer);
        }

        // Goes through the GameObject menu path, then stands in for the name window, which sets the rig's layer.
        CompositionLayer CreateRigFromMenu()
        {
            CompositionLayerEditorUtils.CreateLayerGameObjectMenuItem(typeof(ProjectionLayerRigData));
            ProjectionEyeRigUtil.CloseWindow();

            var layer = Selection.activeGameObject.GetComponent<CompositionLayer>();
            layer.gameObject.layer = k_RigGameObjectLayer;
            m_TrackedLayers.Add(layer);
            return layer;
        }

        static EmulatedCompositionLayer CreateEmulatedLayer(CompositionLayer layer)
        {
            var emulatedLayer = new EmulatedCompositionLayer { CompositionLayer = layer };
            emulatedLayer.ChangeEmulatedLayerDataType(
                EmulatedCompositionLayerUtils.GetEmulatedLayerDataType(layer.LayerData.GetType()));
            emulatedLayer.UpdateLayer();
            return emulatedLayer;
        }

        static (Camera leftCamera, Camera rightCamera) GetChildCameras(CompositionLayer layer)
        {
            var cameras = layer.GetComponentsInChildren<Camera>(true);
            Assert.AreEqual(2, cameras.Length, "The rig does not have exactly two cameras.");
            return (cameras[0], cameras[1]);
        }
    }
}
