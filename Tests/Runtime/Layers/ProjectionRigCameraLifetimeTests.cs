using System.Threading.Tasks;
using NUnit.Framework;
using Unity.XR.CompositionLayers.Emulation;
using Unity.XR.CompositionLayers.Extensions;
using Unity.XR.CompositionLayers.Layers;
using UnityEngine;

using UnityObject = UnityEngine.Object;

namespace Unity.XR.CompositionLayers.Tests
{
    /// <summary>
    /// Specifies that emulation never destroys a projection rig's cameras (UUM-160120).
    /// </summary>
    class ProjectionRigCameraLifetimeTests : CompositionLayerManagerTestBase
    {
        const int k_GameObjectLayer = 5;
        const int k_UpdatesToObserve = 5;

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

        [Test]
        public async Task EmulatedRig_ProviderReconnect_KeepsCamerasAndRenders()
        {
            var (layer, leftCamera, rightCamera) = CreateActiveProjectionRig();
            await WaitForUpdates();
            Assert.IsTrue(leftCamera.targetTexture, "Precondition: the rig is not being emulated.");

            EmulatedLayerProvider.DisconnectEmulatedLayerProvider();
            EmulatedLayerProvider.ConnectEmulatedLayerProvider();
            await WaitForUpdates();

            Assert.IsTrue(leftCamera, "The provider disconnect destroyed the Left Camera.");
            Assert.IsTrue(rightCamera, "The provider disconnect destroyed the Right Camera.");
            var texturesExtension = layer.GetComponent<TexturesExtension>();
            Assert.IsTrue(leftCamera.targetTexture, "The Left Camera has no live eye texture.");
            Assert.IsTrue(rightCamera.targetTexture, "The Right Camera has no live eye texture.");
            Assert.AreSame(texturesExtension.LeftTexture, leftCamera.targetTexture);
            Assert.AreSame(texturesExtension.RightTexture, rightCamera.targetTexture);
        }

        [Test]
        public void EmulatedRig_Dispose_ReleasesTexturesAndKeepsSceneObjects()
        {
            var (layer, leftCamera, rightCamera) = CreateActiveProjectionRig();
            layer.gameObject.layer = k_GameObjectLayer;
            var emulatedLayer = new EmulatedCompositionLayer { CompositionLayer = layer };
            emulatedLayer.ChangeEmulatedLayerDataType(
                EmulatedCompositionLayerUtils.GetEmulatedLayerDataType(layer.LayerData.GetType()));
            emulatedLayer.UpdateLayer();
            var leftTexture = leftCamera.targetTexture;
            var rightTexture = rightCamera.targetTexture;
            Assert.IsTrue(leftTexture, "Precondition: the rig did not create its eye textures.");

            emulatedLayer.Dispose();

            Assert.IsTrue(leftCamera, "Dispose destroyed the Left Camera.");
            Assert.IsTrue(rightCamera, "Dispose destroyed the Right Camera.");
            Assert.IsNull(leftCamera.targetTexture);
            Assert.IsNull(rightCamera.targetTexture);
            Assert.IsFalse(leftTexture, "Dispose did not release the left eye texture.");
            Assert.IsFalse(rightTexture, "Dispose did not release the right eye texture.");
            Assert.AreEqual(k_GameObjectLayer, layer.gameObject.layer);
        }

        static async Task WaitForUpdates()
        {
            for (var i = 0; i < k_UpdatesToObserve; i++)
            {
                await Awaitable.NextFrameAsync();
            }
        }

        (CompositionLayer layer, Camera leftCamera, Camera rightCamera) CreateActiveProjectionRig()
        {
            var layer = CreateLayerGameObject(false);
            var leftCamera = new GameObject("Left Camera").AddComponent<Camera>();
            var rightCamera = new GameObject("Right Camera").AddComponent<Camera>();
            leftCamera.transform.SetParent(layer.transform, false);
            rightCamera.transform.SetParent(layer.transform, false);

            layer.ChangeLayerDataType<ProjectionLayerRigData>();
            layer.gameObject.AddComponent<TexturesExtension>();

            layer.gameObject.SetActive(true);
            m_TrackedLayers.Add(layer);
            return (layer, leftCamera, rightCamera);
        }
    }
}
