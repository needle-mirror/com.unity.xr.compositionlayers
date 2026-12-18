using System;

namespace Unity.XR.CompositionLayers.Rendering
{
    public partial class MirrorViewRenderer
    {
        /// <summary>
        /// Obsolete. Use <see cref="AlphaBlendMode"/> instead.
        /// </summary>
        [Obsolete("AlphaMode is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use AlphaBlendMode instead.")]
        public ImageFilters.AlphaMode AlphaMode = ImageFilters.AlphaMode.Opaque;
    }
}
