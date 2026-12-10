using System.Collections.Generic;
using NUnit.Framework;
using Unity.XR.CompositionLayers.Layers;
using Unity.XR.CompositionLayers.Provider;
using Unity.XR.CompositionLayers.Services;
using LayerInfo = Unity.XR.CompositionLayers.Services.CompositionLayerManager.LayerInfo;
using UnityObject = UnityEngine.Object;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    class EditorRescanTests : CompositionLayerManagerTestBase
    {
        static CompositionLayerManager Manager => CompositionLayerManager.Instance;

        [TestCase(1)]
        [TestCase(3)]
        public void Rescans_LeaveProvidersOnlyTheCurrentLayers(int rescanCount)
        {
            var quad = CreateActiveLayer<QuadLayerData>();
            var cylinder = CreateActiveLayer<CylinderLayerData>();
            var provider = new LiveLayerProvider();
            Manager.LayerProvider = provider;
            Manager.Update();

            for (var i = 0; i < rescanCount; i++)
            {
                Manager.FindAllLayersInScene();
                Manager.Update();
            }

            Assert.IsTrue(CompositionLayerManager.TryGetLayerId(quad, out var quadId));
            Assert.IsTrue(CompositionLayerManager.TryGetLayerId(cylinder, out var cylinderId));
            CollectionAssert.IsSubsetOf(new[] { quadId, cylinderId }, provider.LiveLayerIds);
            Assert.AreEqual(Manager.CompositionLayers.Count, provider.LiveLayerIds.Count,
                "A provider still holds a layer under an id from before a re-scan.");
            Assert.IsEmpty(provider.OverlappingIds, "ILayerProvider.UpdateLayers lists overlap.");
        }

        [Test]
        public void TwoRescansBeforeAnUpdate_GiveEveryLayerItsOwnId()
        {
            CreateActiveLayer<QuadLayerData>();
            CreateActiveLayer<CylinderLayerData>();
            var provider = new LiveLayerProvider();
            Manager.LayerProvider = provider;
            Manager.Update();

            Manager.FindAllLayersInScene();
            Manager.FindAllLayersInScene();
            Manager.Update();

            // A freed id handed out twice would put two layers under one id after the next re-scan.
            Manager.FindAllLayersInScene();
            Manager.Update();

            var layerIds = new HashSet<int>();
            foreach (var layer in Manager.CompositionLayers)
            {
                Assert.IsTrue(CompositionLayerManager.TryGetLayerId(layer, out var layerId));
                Assert.IsTrue(layerIds.Add(layerId), $"Two layers share id {layerId}.");
            }

            Assert.AreEqual(layerIds.Count, provider.LiveLayerIds.Count);
        }

        [Test]
        public void LayerDestroyedWithoutOnDestroy_IsReportedRemoved()
        {
            // A layer that was never active never runs OnDestroy, so nothing else reports it.
            var layer = CreateLayerGameObject(false);
            Manager.FindAllLayersInScene();
            Manager.Update();
            Assert.IsTrue(CompositionLayerManager.TryGetLayerId(layer, out var layerId));

            UnityObject.DestroyImmediate(layer.gameObject);
            Manager.Update();

            CollectionAssert.Contains(lastRemovedLayers, layerId);
        }

        // Tracks the layers a provider has been told exist, across every update.
        class LiveLayerProvider : ILayerProvider
        {
            public readonly HashSet<int> LiveLayerIds = new();
            public readonly List<int> OverlappingIds = new();

            public void SetInitialState(List<LayerInfo> layers)
            {
                foreach (var layerInfo in layers)
                {
                    LiveLayerIds.Add(layerInfo.Id);
                }
            }

            public void CleanupState()
            {
                LiveLayerIds.Clear();
            }

            public void UpdateLayers(List<LayerInfo> createdLayers, List<int> removedLayers,
                List<LayerInfo> modifiedLayers, List<LayerInfo> activeLayers)
            {
                foreach (var layerInfo in createdLayers)
                {
                    if (removedLayers.Contains(layerInfo.Id))
                        OverlappingIds.Add(layerInfo.Id);
                }

                foreach (var layerId in removedLayers)
                {
                    LiveLayerIds.Remove(layerId);
                }

                foreach (var layerInfo in createdLayers)
                {
                    LiveLayerIds.Add(layerInfo.Id);
                }
            }

            public void LateUpdate() { }
        }
    }
}
