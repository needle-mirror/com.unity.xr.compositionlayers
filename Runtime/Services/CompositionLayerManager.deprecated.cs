using System;
using UnityEngine;

namespace Unity.XR.CompositionLayers.Services
{
    public sealed partial class CompositionLayerManager
    {
        /// <summary>
        /// Obsolete. Use <see cref="MainCameraCache"/> instead.
        /// </summary>
        [Obsolete("mainCameraCache is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use MainCameraCache instead.")]
        public static Camera mainCameraCache => MainCameraCache;
    }
}
