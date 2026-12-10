using System;

namespace Unity.XR.CompositionLayers.Extensions
{
    public partial class TexturesExtension
    {
        /// <summary>
        /// Obsolete. Use <see cref="SourceTexture"/> instead.
        /// </summary>
        [Obsolete("sourceTexture is no longer supported as of Composition Layers 7.0.0-pre.2. Use SourceTexture instead. (UnityUpgradable) -> SourceTexture", true)]
        public SourceTextureEnum sourceTexture
        {
            get => SourceTexture;
            set => SourceTexture = value;
        }
    }
}
