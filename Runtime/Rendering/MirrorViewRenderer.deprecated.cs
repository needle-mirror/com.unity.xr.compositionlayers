using System;
using UnityEngine;

namespace Unity.XR.CompositionLayers.Rendering
{
    public partial class MirrorViewRenderer
    {
        /// <summary>
        /// Obsolete. Use <see cref="AlphaBlendMode"/> instead.
        /// </summary>
        [Obsolete("AlphaMode is no longer supported as of Composition Layers 7.0.0-pre.2. Use AlphaBlendMode instead.", true)]
        [NonSerialized]
        public ImageFilters.AlphaMode AlphaMode = ImageFilters.AlphaMode.Opaque;
    }
}
