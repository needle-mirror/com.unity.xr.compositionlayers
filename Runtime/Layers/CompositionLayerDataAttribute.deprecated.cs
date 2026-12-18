using System;

namespace Unity.XR.CompositionLayers.Layers
{
    public sealed partial class CompositionLayerDataAttribute
    {
        /// <summary>
        /// Obsolete. Use <see cref="SuggestedExtensionTypes"/> instead.
        /// </summary>
        [Obsolete("SuggestedExtenstionTypes is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use SuggestedExtensionTypes instead.")]
        public Type[] SuggestedExtenstionTypes = Type.EmptyTypes;
    }
}
