using System.Threading.Tasks;
using NUnit.Framework;
using Unity.XR.CompositionLayers.Extensions;
using Unity.XR.CompositionLayers.Layers;

namespace Unity.XR.CompositionLayers.Tests
{
    class ReportChangeTests : CompositionLayerManagerTestBase
    {
        [Test]
        public async Task ReportChange_ReportsModified_ThenSettles([Values] bool fromExtension)
        {
            var layer = CreateActiveLayer<QuadLayerData>();
            var extension = layer.gameObject.AddComponent<ColorScaleBiasExtension>();
            await new WaitForUpdateCall(this);
            await new WaitForUpdateCall(this);
            Assert.IsFalse(hasModifiedLayers);

            if (fromExtension)
            {
                extension.ReportChange();
            }
            else
            {
                layer.LayerData.ReportChange();
            }

            await new WaitForUpdateCall(this);
            Assert.IsTrue(hasModifiedLayers);
            Assert.AreEqual(layer, lastModifiedLayers[0].Layer);

            await new WaitForUpdateCall(this);
            Assert.IsFalse(hasModifiedLayers);
        }
    }
}
