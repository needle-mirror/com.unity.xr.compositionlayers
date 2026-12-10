using System;
using UnityEngine;

namespace Unity.XR.CompositionLayers.Services
{
    public sealed partial class CompositionLayerManager
    {
        /// <summary>
        /// Obsolete. Use <see cref="MainCameraCache"/> instead.
        /// </summary>
        [Obsolete("mainCameraCache is no longer supported as of Composition Layers 7.0.0-pre.2. Use MainCameraCache instead. (UnityUpgradable) -> MainCameraCache", true)]
        public static Camera mainCameraCache => MainCameraCache;
    }
}
