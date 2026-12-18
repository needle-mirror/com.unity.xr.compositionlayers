using System;

namespace Unity.XR.CompositionLayers.Extensions
{
    public partial class TexturesExtension
    {
        /// <summary>
        /// Obsolete. Use <see cref="SourceTexture"/> instead.
        /// </summary>
        [Obsolete("sourceTexture is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use SourceTexture instead.")]
        public SourceTextureEnum sourceTexture
        {
            get => SourceTexture;
            set => SourceTexture = value;
        }
    }
}
