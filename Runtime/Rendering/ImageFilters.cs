using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace Unity.XR.CompositionLayers.Rendering
{
    /// <summary>
    /// Provides image filtering and blitting functionalities for composition layers in XR applications.
    /// </summary>
    public static partial class ImageFilters
    {
        /// <summary>
        /// Defines the alpha blending modes.
        /// </summary>
        public enum AlphaMode
        {
            /// <summary>
            /// Opaque alpha mode.
            /// </summary>
            Opaque,

            /// <summary>
            /// Alpha blending mode.
            /// </summary>
            Alpha,

            /// <summary>
            /// Premultiplied alpha blending mode.
            /// </summary>
            Premultiply,
        };

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        [Obsolete("ImageFilters.RenderPipeline is not intended for use outside the Composition Layers package and is " +
            "no longer supported as of Composition Layers 7.0.0-pre.2.", true)]
        public enum RenderPipeline
        {
            /// <summary>
            /// Obsolete. The Built-in Render Pipeline is no longer supported for layer emulation or the Mirror View Renderer.
            /// </summary>
            [Obsolete("Built-in Render Pipeline support was removed in Composition Layers 7.0.0-pre.1. Use Universal. This value will be removed in a future release.")]
            Builtin = 0,
            /// <summary>
            /// Universal Render Pipeline.
            /// </summary>
            Universal = 1,
            /// <summary>
            /// High Definition Render Pipeline.
            /// </summary>
            [Obsolete("High Definition Render Pipeline support for layer emulation and the Mirror View Renderer is obsolete as of Composition Layers 7.0.0-pre.1 and will be removed in a future release. Use the Universal Render Pipeline.")]
            HighDefinition = 2,
        }

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        [Obsolete("ImageFilters.HDRParams is not intended for use outside the Composition Layers package and is no " +
            "longer supported as of Composition Layers 7.0.0-pre.2.", true)]
        public struct HDRParams
        {
            /// <summary>
            /// Indicates whether HDR encoding is enabled.
            /// </summary>
            public bool hdrEncoded;

            /// <summary>
            /// The color gamut used.
            /// </summary>
            public ColorGamut colorGamut;

            /// <summary>
            /// The nits value for paper white.
            /// </summary>
            public float nitsForPaperWhite;

            /// <summary>
            /// The maximum display nits.
            /// </summary>
            public float maxDisplayNits;

            /// <summary>
            /// Gets an inactive HDR parameters instance with default values.
            /// </summary>
            public static HDRParams inactiveHdrParams => FromBlitter(ImageBlitter.HDRParams.inactiveHdrParams);

            /// <summary>
            /// Implicitly converts an <see cref="HDROutputSettings"/> to <see cref="HDRParams"/>.
            /// </summary>
            /// <param name="hdrSettings">The HDR output settings to convert.</param>
            /// <returns> New HDR parameters for image processing.</returns>
            public static implicit operator HDRParams(HDROutputSettings hdrSettings)
            {
                return FromBlitter(hdrSettings);
            }

            /// <summary>
            /// Returns a string representation of the HDR parameters.
            /// </summary>
            /// <returns>A string describing the HDR parameters.</returns>
            public override string ToString() => ToBlitter().ToString();

            internal static HDRParams FromBlitter(in ImageBlitter.HDRParams hdrParams)
            {
                return new HDRParams
                {
                    hdrEncoded = hdrParams.hdrEncoded,
                    colorGamut = hdrParams.colorGamut,
                    nitsForPaperWhite = hdrParams.nitsForPaperWhite,
                    maxDisplayNits = hdrParams.maxDisplayNits,
                };
            }

            internal ImageBlitter.HDRParams ToBlitter()
            {
                return new ImageBlitter.HDRParams
                {
                    hdrEncoded = hdrEncoded,
                    colorGamut = colorGamut,
                    nitsForPaperWhite = nitsForPaperWhite,
                    maxDisplayNits = maxDisplayNits,
                };
            }
        }

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        [Obsolete("ImageFilters.BlitParams is not intended for use outside the Composition Layers package and is no " +
            "longer supported as of Composition Layers 7.0.0-pre.2.", true)]
        public struct BlitParams
        {
            /// <summary>
            /// The source texture to blit.
            /// </summary>
            public Texture sourceTexture;

            /// <summary>
            /// The array slice of the source texture.
            /// </summary>
            public int sourceTextureArraySlice;

            /// <summary>
            /// The source rectangle.
            /// </summary>
            public Rect sourceRect;

            /// <summary>
            /// The destination rectangle.
            /// </summary>
            public Rect destRect;

            /// <summary>
            /// The HDR parameters for the source texture.
            /// </summary>
            public HDRParams sourceHdrParams;

            /// <summary>
            /// The alpha blending mode.
            /// </summary>
            public AlphaMode alphaMode;

            /// <summary>
            /// The foveated rendering information.
            /// </summary>
            public IntPtr foveatedRenderingInfo;

            /// <summary>
            /// The render pipeline used.
            /// </summary>
            public RenderPipeline renderPipeline;

            /// <summary>
            /// Initializes a new instance of the <see cref="BlitParams"/> struct with the specified source texture.
            /// </summary>
            /// <param name="sourceTexture">The source texture to blit.</param>
            public BlitParams(Texture sourceTexture)
                : this(sourceTexture, 0)
            { }

            /// <summary>
            /// Initializes a new instance of the <see cref="BlitParams"/> struct with the specified source texture
            /// and array slice.
            /// </summary>
            /// <param name="sourceTexture">The source texture to blit.</param>
            /// <param name="sourceTextureArraySlice">The array slice of the source texture.</param>
            public BlitParams(Texture sourceTexture, int sourceTextureArraySlice)
            {
                this = FromBlitter(new ImageBlitter.BlitParams(sourceTexture, sourceTextureArraySlice));
            }

            /// <summary>
            /// Returns a string representation of the blit parameters.
            /// </summary>
            /// <returns>A string describing the blit parameters.</returns>
            public override string ToString() => ToBlitter().ToString();

            static BlitParams FromBlitter(in ImageBlitter.BlitParams blitParams)
            {
                return new BlitParams
                {
                    sourceTexture = blitParams.sourceTexture,
                    sourceTextureArraySlice = blitParams.sourceTextureArraySlice,
                    sourceRect = blitParams.sourceRect,
                    destRect = blitParams.destRect,
                    sourceHdrParams = HDRParams.FromBlitter(blitParams.sourceHdrParams),
                    alphaMode = blitParams.alphaMode,
                    foveatedRenderingInfo = blitParams.foveatedRenderingInfo,
                    renderPipeline = (RenderPipeline)blitParams.renderPipeline,
                };
            }

            internal ImageBlitter.BlitParams ToBlitter()
            {
                return new ImageBlitter.BlitParams
                {
                    sourceTexture = sourceTexture,
                    sourceTextureArraySlice = sourceTextureArraySlice,
                    sourceRect = sourceRect,
                    destRect = destRect,
                    sourceHdrParams = sourceHdrParams.ToBlitter(),
                    alphaMode = alphaMode,
                    foveatedRenderingInfo = foveatedRenderingInfo,
                    renderPipeline = (ImageBlitter.RenderPipeline)renderPipeline,
                };
            }
        }

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        [Obsolete("ImageFilters.TargetParams is not intended for use outside the Composition Layers package and is " +
            "no longer supported as of Composition Layers 7.0.0-pre.2.", true)]
        public struct TargetParams
        {
            /// <summary>
            /// The render target texture.
            /// </summary>
            public RenderTexture renderTarget;

            /// <summary>
            /// The target display index.
            /// </summary>
            public int targetDisplay;

            /// <summary>
            /// The HDR parameters for the target.
            /// </summary>
            public HDRParams hdrParams;

            /// <summary>
            /// Initializes a new instance of the <see cref="TargetParams"/> struct with the specified render target.
            /// </summary>
            /// <param name="renderTarget">The render target texture.</param>
            public TargetParams(RenderTexture renderTarget)
            {
                this = FromBlitter(new ImageBlitter.TargetParams(renderTarget));
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="TargetParams"/> struct with the specified target display.
            /// </summary>
            /// <param name="targetDisplay">The target display index.</param>
            public TargetParams(int targetDisplay)
            {
                this = FromBlitter(new ImageBlitter.TargetParams(targetDisplay));
            }

            /// <summary>
            /// Returns a string representation of the target parameters.
            /// </summary>
            /// <returns>A string describing the target parameters.</returns>
            public override string ToString() => ToBlitter().ToString();

            static TargetParams FromBlitter(in ImageBlitter.TargetParams targetParams)
            {
                return new TargetParams
                {
                    renderTarget = targetParams.renderTarget,
                    targetDisplay = targetParams.targetDisplay,
                    hdrParams = HDRParams.FromBlitter(targetParams.hdrParams),
                };
            }

            internal ImageBlitter.TargetParams ToBlitter()
            {
                return new ImageBlitter.TargetParams
                {
                    renderTarget = renderTarget,
                    targetDisplay = targetDisplay,
                    hdrParams = hdrParams.ToBlitter(),
                };
            }
        }

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        [Obsolete("ImageFilters.MirrorViewParams is not intended for use outside the Composition Layers package and " +
            "is no longer supported as of Composition Layers 7.0.0-pre.2.", true)]
        public struct MirrorViewParams
        {
            /// <summary>
            /// The XR display subsystem.
            /// </summary>
            public XRDisplaySubsystem displaySubsystem;

            /// <summary>
            /// The main camera.
            /// </summary>
            public Camera mainCamera;

            /// <summary>
            /// The mirror view camera.
            /// </summary>
            public Camera mirrorViewCamera;

            /// <summary>
            /// The blit mode.
            /// </summary>
            public int blitMode;

            /// <summary>
            /// The alpha blending mode.
            /// </summary>
            public AlphaMode alphaMode;

            /// <summary>
            /// The render pipeline used.
            /// </summary>
            public RenderPipeline renderPipeline;

            internal ImageBlitter.MirrorViewParams ToBlitter()
            {
                return new ImageBlitter.MirrorViewParams
                {
                    displaySubsystem = displaySubsystem,
                    mainCamera = mainCamera,
                    mirrorViewCamera = mirrorViewCamera,
                    blitMode = blitMode,
                    alphaMode = alphaMode,
                    renderPipeline = (ImageBlitter.RenderPipeline)renderPipeline,
                };
            }
        }

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        [Obsolete("ImageFilters.BeginBatch is not intended for use outside the Composition Layers package and is no " +
            "longer supported as of Composition Layers 7.0.0-pre.2.", true)]
        public static void BeginBatch() => ImageBlitter.BeginBatch();

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        [Obsolete("ImageFilters.EndBatch is not intended for use outside the Composition Layers package and is no " +
            "longer supported as of Composition Layers 7.0.0-pre.2.", true)]
        public static void EndBatch() => ImageBlitter.EndBatch();

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        /// <param name="blitParam">Parameters for the blit operation.</param>
        /// <param name="targetParams">Parameters for the blit target.</param>
        [Obsolete("ImageFilters.Blit is not intended for use outside the Composition Layers package and is no longer " +
            "supported as of Composition Layers 7.0.0-pre.2.", true)]
        public static void Blit(in BlitParams blitParam, in TargetParams targetParams)
        {
            ImageBlitter.Blit(blitParam.ToBlitter(), targetParams.ToBlitter());
        }

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        /// <param name="cmd">The command buffer to use.</param>
        /// <param name="blitParam">Parameters for the blit operation.</param>
        /// <param name="targetDisplay">The target display index.</param>
        [Obsolete("ImageFilters.Blit is not intended for use outside the Composition Layers package and is no longer " +
            "supported as of Composition Layers 7.0.0-pre.2.", true)]
        public static void Blit(CommandBuffer cmd, in BlitParams blitParam, int targetDisplay)
        {
            ImageBlitter.Blit(cmd, blitParam.ToBlitter(), targetDisplay);
        }

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        /// <param name="cmd">The command buffer to use.</param>
        /// <param name="blitParam">Parameters for the blit operation.</param>
        /// <param name="targetParams">Parameters for the blit target.</param>
        [Obsolete("ImageFilters.Blit is not intended for use outside the Composition Layers package and is no longer " +
            "supported as of Composition Layers 7.0.0-pre.2.", true)]
        public static void Blit(CommandBuffer cmd, in BlitParams blitParam, in TargetParams targetParams)
        {
            ImageBlitter.Blit(cmd, blitParam.ToBlitter(), targetParams.ToBlitter());
        }

        /// <summary>
        /// Obsolete. Not intended for use outside the Composition Layers package.
        /// </summary>
        /// <param name="cmd">The command buffer to use.</param>
        /// <param name="mirrorViewParams">Parameters for the mirror view blit operation.</param>
        [Obsolete("ImageFilters.BlitMirrorView is not intended for use outside the Composition Layers package and is " +
            "no longer supported as of Composition Layers 7.0.0-pre.2.", true)]
        public static void BlitMirrorView(CommandBuffer cmd, in MirrorViewParams mirrorViewParams)
        {
            ImageBlitter.BlitMirrorView(cmd, mirrorViewParams.ToBlitter());
        }
    }
}
