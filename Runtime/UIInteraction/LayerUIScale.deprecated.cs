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
        [Obsolete("texturesExtension is no longer supported as of Composition Layers 7.0.0-pre.2. Use TexturesExtension instead.", true)]
        protected TexturesExtension texturesExtension;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasRect"/> instead.
        /// </summary>
        [Obsolete("canvasRect is no longer supported as of Composition Layers 7.0.0-pre.2. Use CanvasRect instead.", true)]
        protected RectTransform canvasRect;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasSizeX"/> instead.
        /// </summary>
        [Obsolete("canvasSizeX is no longer supported as of Composition Layers 7.0.0-pre.2. Use CanvasSizeX instead.", true)]
        protected float canvasSizeX = -1;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasSizeY"/> instead.
        /// </summary>
        [Obsolete("canvasSizeY is no longer supported as of Composition Layers 7.0.0-pre.2. Use CanvasSizeY instead.", true)]
        protected float canvasSizeY = -1;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasScaleX"/> instead.
        /// </summary>
        [Obsolete("canvasScaleX is no longer supported as of Composition Layers 7.0.0-pre.2. Use CanvasScaleX instead.", true)]
        protected float canvasScaleX = -1;

        /// <summary>
        /// Obsolete. Use <see cref="CanvasScaleY"/> instead.
        /// </summary>
        [Obsolete("canvasScaleY is no longer supported as of Composition Layers 7.0.0-pre.2. Use CanvasScaleY instead.", true)]
        protected float canvasScaleY = -1;
    }
}
