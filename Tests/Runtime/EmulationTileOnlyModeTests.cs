#if UNITY_RENDER_PIPELINES_UNIVERSAL
using System.Threading.Tasks;
using NUnit.Framework;
using Unity.XR.CompositionLayers.Emulation;
using Unity.XR.CompositionLayers.Layers;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

using UnityObject = UnityEngine.Object;

namespace Unity.XR.CompositionLayers.Tests
{
    // Tile-Only Mode rejects passes that need intermediate textures.
    class EmulationTileOnlyModeTests : CompositionLayerManagerTestBase
    {
        const int k_RenderCount = 3;

        Camera m_MainCamera;
        UniversalRendererData m_RendererData;
        UniversalRenderPipelineAsset m_PipelineAsset;
        RenderPipelineAsset m_PreviousDefaultPipeline;
        RenderPipelineAsset m_PreviousQualityPipeline;

        protected override void Setup()
        {
            base.Setup();

            m_PreviousDefaultPipeline = GraphicsSettings.defaultRenderPipeline;
            m_PreviousQualityPipeline = QualitySettings.renderPipeline;
            m_RendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            m_RendererData.tileOnlyMode = true;
            m_PipelineAsset = UniversalRenderPipelineAsset.Create(m_RendererData);
            GraphicsSettings.defaultRenderPipeline = m_PipelineAsset;
            QualitySettings.renderPipeline = m_PipelineAsset;

            m_MainCamera = new GameObject("Main Camera").AddComponent<Camera>();
            m_MainCamera.tag = "MainCamera";
            EmulatedLayerProvider.ConnectEmulatedLayerProvider();
        }

        protected override void Teardown()
        {
            EmulatedLayerProvider.DisconnectEmulatedLayerProvider();
            if (m_MainCamera != null)
            {
                UnityObject.DestroyImmediate(m_MainCamera.gameObject);
            }

            GraphicsSettings.defaultRenderPipeline = m_PreviousDefaultPipeline;
            QualitySettings.renderPipeline = m_PreviousQualityPipeline;
            UnityObject.DestroyImmediate(m_PipelineAsset);
            UnityObject.DestroyImmediate(m_RendererData);

            base.Teardown();
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task TileOnlyMode_QuadLayer_RendersWithoutErrors(bool emulated)
        {
            if (emulated)
            {
                ForgetNativeProvider();
            }

            var layer = CreateActiveLayer<QuadLayerData>();
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();

            var expectedRenderPath = emulated ? CompositionLayerRenderPath.Emulated : CompositionLayerRenderPath.Native;
            Assert.AreEqual(expectedRenderPath, layer.RenderPath);
            Assert.AreEqual(emulated, EmulatedLayerProvider.IsSupported(m_MainCamera));

            for (var i = 0; i < k_RenderCount; i++)
            {
                if (Application.isBatchMode)
                {
                    m_MainCamera.Render();
                }

                await Awaitable.NextFrameAsync();
            }

            LogAssert.NoUnexpectedReceived();
        }
    }
}
#endif
