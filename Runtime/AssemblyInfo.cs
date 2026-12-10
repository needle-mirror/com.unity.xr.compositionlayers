using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Unity.XR.CompositionLayers.Editor")]
[assembly: InternalsVisibleTo("Unity.XR.CompositionLayers.Tests")]
[assembly: InternalsVisibleTo("Unity.XR.CompositionLayers.Editor.Tests")]
[assembly: InternalsVisibleTo("Unity.XR.Oculus")]
// PSVR2 renders its reprojection layers through ImageBlitter (BlitParams, TargetParams, Blit, BeginBatch, EndBatch).
[assembly: InternalsVisibleTo("Unity.XR.PSVR2")]
[assembly: InternalsVisibleTo("Unity.XR.Simulation")]
[assembly: InternalsVisibleTo("Unity.XR.CompositionLayers.UIInteraction")]
