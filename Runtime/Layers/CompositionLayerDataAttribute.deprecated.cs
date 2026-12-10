using System;

namespace Unity.XR.CompositionLayers.Layers
{
    public sealed partial class CompositionLayerDataAttribute
    {
        /// <summary>
        /// Obsolete. Use <see cref="SuggestedExtensionTypes"/> instead.
        /// </summary>
        [Obsolete("SuggestedExtenstionTypes is no longer supported as of Composition Layers 7.0.0-pre.2. Use SuggestedExtensionTypes instead.", true)]
        public Type[] SuggestedExtenstionTypes = Type.EmptyTypes;
    }
}
