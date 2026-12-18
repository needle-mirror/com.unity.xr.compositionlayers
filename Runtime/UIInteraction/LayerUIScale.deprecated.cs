using System;
using UnityEngine;
using Unity.XR.CompositionLayers.Extensions;

namespace Unity.XR.CompositionLayers.UIInteraction
{
    public partial class LayerUIScale
    {
        /// <summary>
        /// Obsolete. Use <see cref="TexturesExtension"/> instead.
        /// </summary>
        [Obsolete("texturesExtension is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use TexturesExtension instead.")]
        protected TexturesExtension texturesExtension;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasRect"/> instead.
        /// </summary>
        [Obsolete("canvasRect is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use CanvasRect instead.")]
        protected RectTransform canvasRect;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasSizeX"/> instead.
        /// </summary>
        [Obsolete("canvasSizeX is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use CanvasSizeX instead.")]
        protected float canvasSizeX = -1;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasSizeY"/> instead.
        /// </summary>
        [Obsolete("canvasSizeY is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use CanvasSizeY instead.")]
        protected float canvasSizeY = -1;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasScaleX"/> instead.
        /// </summary>
        [Obsolete("canvasScaleX is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use CanvasScaleX instead.")]
        protected float canvasScaleX = -1;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasScaleY"/> instead.
        /// </summary>
        [Obsolete("canvasScaleY is obsolete as of Composition Layers 2.7.0 and will be removed in a future release. Use CanvasScaleY instead.")]
        protected float canvasScaleY = -1;
    }
}
