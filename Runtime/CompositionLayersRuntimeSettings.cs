using System;
using Unity.XR.CompositionLayers.Layers;
using Unity.XR.CoreUtils.Collections;
using UnityEngine;

namespace Unity.XR.CompositionLayers
{
    /// <summary>
    /// Project-wide Composition Layers settings, edited in Project Settings > XR Plug-in Management >
    /// Composition Layers.
    /// </summary>
    public partial class CompositionLayersRuntimeSettings : ScriptableObject
    {
        internal const float k_InitialLogoDuration = 3.0f;
        internal const float k_InitialLogoFadeInDuration = 2.0f;
        internal const float k_InitialLogoFadeOutDuration = 1.0f;
        internal const float k_NoEarlierSplashDuration = -1.0f;

        [SerializeField, HideInInspector]
        Shader m_UberShader;

        [SerializeField, HideInInspector]
        Shader m_ColorScaleBiasShader;

        [SerializeField, HideInInspector]
        Shader m_BlitCopyHDRShader;

        [SerializeField]
        [Tooltip("Draws composition layers through emulation in standalone players without an XR display. " +
            "Ignored when an XR display is running.")]
        bool m_EmulationInStandalone = false;

        [SerializeField]
        [Tooltip("Enable or disable the splash screen.")]
        bool m_EnableSplashScreen = false;

        [SerializeField]
        [Tooltip("Logos the splash screen shows, in order.")]
        SplashLogo[] m_SplashLogos =
        {
            new SplashLogo(null, k_InitialLogoDuration, k_InitialLogoFadeInDuration, k_InitialLogoFadeOutDuration),
        };

        // The single splash image and timing an earlier version saved, used until the asset is converted. A new or
        // converted asset has no image and -1 durations, while an asset saved by an earlier version has its values.
        // The settings page edits them like the first logo's fields, so Min keeps an edit from reading as converted.
        [SerializeField, HideInInspector]
        [Tooltip("Image to display for this logo. If empty, the splash screen shows the Made with Unity logo.")]
        Texture m_SplashImage;

        [SerializeField, HideInInspector, Min(0.0f)]
        [Tooltip("Time in seconds that this logo stays fully visible.")]
        float m_SplashDuration = k_NoEarlierSplashDuration;

        [SerializeField, HideInInspector, Min(0.0f)]
        [Tooltip("Time in seconds that this logo takes to fade in.")]
        float m_FadeInDuration = k_NoEarlierSplashDuration;

        [SerializeField, HideInInspector, Min(0.0f)]
        [Tooltip("Time in seconds that this logo takes to fade out.")]
        float m_FadeOutDuration = k_NoEarlierSplashDuration;

        [SerializeField]
        [Tooltip("Background type of the splash screen.")]
        SplashBackgroundType m_BackgroundType = SplashBackgroundType.SolidColor;

        [SerializeField]
        [Tooltip("Background color of the splash screen.")]
        Color m_BackgroundColor = new Color(0.1372549f, 0.1215686f, 0.1254902f, 1.0f);

        [SerializeField, Min(0.0f)]
        [Tooltip("Speed at which the layer lerps to the follow position.")]
        float m_FollowSpeed = 2.0f;

        [SerializeField]
        [Tooltip("Distance from the camera to the splash screen.")]
        float m_FollowDistance = 2.0f;

        [SerializeField]
        [Tooltip("Lock the splash screen to the horizon.")]
        bool m_LockToHorizon = true;

        [SerializeField]
        [Tooltip("Type of layer the splash screen is drawn on.")]
        Layer m_LayerType = Layer.Quad;

        [SerializeField]
        QuadLayerData m_QuadLayerData = new QuadLayerData();

        [SerializeField]
        CylinderLayerData m_CylinderLayerData = new CylinderLayerData();

        /// <summary>
        /// Defines the types of layers that can be used.
        /// </summary>
        public enum Layer
        {
            /// <summary>
            /// Quad Layer
            /// </summary>
            Quad,

            /// <summary>
            /// Cylinder Layer
            /// </summary>
            Cylinder
        }

        /// <summary>
        /// Defines the types of backgrounds that can be used.
        /// </summary>
        public enum SplashBackgroundType
        {
            /// <summary>
            /// Solid Color Background, uses the background color.
            /// </summary>
            SolidColor,

            /// <summary>
            /// Passthrough Background, uses the passthrough layer.
            /// </summary>
            Passthrough
        }

        /// <summary>
        /// One logo in the splash screen, with its texture and timing.
        /// </summary>
        [Serializable]
        internal struct SplashLogo
        {
            [SerializeField]
            [Tooltip("Image to display for this logo. If empty, the splash screen shows the Made with Unity logo.")]
            Texture m_Texture;

            [SerializeField, Min(0.0f)]
            [Tooltip("Time in seconds that this logo stays fully visible.")]
            float m_Duration;

            [SerializeField, Min(0.0f)]
            [Tooltip("Time in seconds that this logo takes to fade in.")]
            float m_FadeInDuration;

            [SerializeField, Min(0.0f)]
            [Tooltip("Time in seconds that this logo takes to fade out.")]
            float m_FadeOutDuration;

            internal SplashLogo(Texture texture, float duration, float fadeInDuration, float fadeOutDuration)
            {
                m_Texture = texture;
                m_Duration = Mathf.Max(0.0f, duration);
                m_FadeInDuration = Mathf.Max(0.0f, fadeInDuration);
                m_FadeOutDuration = Mathf.Max(0.0f, fadeOutDuration);
            }

            internal Texture Texture => m_Texture;

            internal float Duration => m_Duration;

            internal float FadeInDuration => m_FadeInDuration;

            internal float FadeOutDuration => m_FadeOutDuration;
        }

        /// <summary>
        /// The Uber shader, which draws emulated layers. Assigned by setup.
        /// </summary>
        internal Shader UberShader
        {
            get => m_UberShader;
            set => m_UberShader = value;
        }

        /// <summary>
        /// The Color Scale Bias shader, which applies the Color Scale Bias extension in emulation. Assigned by setup.
        /// </summary>
        internal Shader ColorScaleBiasShader
        {
            get => m_ColorScaleBiasShader;
            set => m_ColorScaleBiasShader = value;
        }

        /// <summary>
        /// The Blit Copy HDR shader, used by the mirror view. Assigned by setup.
        /// </summary>
        internal Shader BlitCopyHDRShader
        {
            get => m_BlitCopyHDRShader;
            set => m_BlitCopyHDRShader = value;
        }

        internal bool IsEmulationInStandaloneEnabled => m_EmulationInStandalone;

        internal bool IsSplashScreenEnabled => m_EnableSplashScreen;

        /// <summary>
        /// The logos the splash screen plays. While <see cref="HasEarlierSplashSettings"/> is true, that's only
        /// <see cref="EarlierSplashLogo"/>, since the saved list isn't editable until the asset is converted.
        /// </summary>
        internal ReadOnlyListSpan<SplashLogo> SplashLogos =>
            HasEarlierSplashSettings ? new(new[] { EarlierSplashLogo }) : new(m_SplashLogos);

        /// <summary>
        /// Whether the asset still has the splash image and timing an earlier version saved. Any saved duration is 0
        /// or more, so an asset saved before a duration field existed still counts when it has an image.
        /// </summary>
        internal bool HasEarlierSplashSettings => m_SplashImage != null
            || m_SplashDuration >= 0.0f
            || m_FadeInDuration >= 0.0f
            || m_FadeOutDuration >= 0.0f;

        /// <summary>
        /// The logo an earlier version's settings describe. A duration that version didn't save gets its default.
        /// </summary>
        internal SplashLogo EarlierSplashLogo => new(
            m_SplashImage,
            GetEarlierDuration(m_SplashDuration, k_InitialLogoDuration),
            GetEarlierDuration(m_FadeInDuration, k_InitialLogoFadeInDuration),
            GetEarlierDuration(m_FadeOutDuration, k_InitialLogoFadeOutDuration));

        internal Texture SplashScreenImage => ActiveSplashLogo.Texture;

        internal SplashBackgroundType SplashScreenBackgroundType => m_BackgroundType;

        internal Color SplashScreenBackgroundColor => m_BackgroundColor;

        internal float SplashScreenDuration => ActiveSplashLogo.Duration;

        internal float SplashScreenFadeInDuration => ActiveSplashLogo.FadeInDuration;

        internal float SplashScreenFadeOutDuration => ActiveSplashLogo.FadeOutDuration;

        SplashLogo ActiveSplashLogo => HasEarlierSplashSettings ? EarlierSplashLogo : FirstSplashLogo;

        SplashLogo FirstSplashLogo => m_SplashLogos.Length > 0 ? m_SplashLogos[0] : default;

        internal float SplashScreenFollowSpeed => m_FollowSpeed;

        internal float SplashScreenFollowDistance => m_FollowDistance;

        internal bool IsSplashScreenLockedToHorizon => m_LockToHorizon;

        internal Layer SplashScreenLayerType => m_LayerType;

        internal QuadLayerData SplashScreenQuadLayerData => m_QuadLayerData;

        internal CylinderLayerData SplashScreenCylinderLayerData => m_CylinderLayerData;

        static float GetEarlierDuration(float savedDuration, float earlierDefault)
        {
            return savedDuration >= 0.0f ? savedDuration : earlierDefault;
        }

#if !UNITY_EDITOR
        // The player only loads the asset that the build added to Preloaded Assets.
        void OnEnable()
        {
            RuntimeSettingsLookup.Register(this);
        }

        void OnDisable()
        {
            RuntimeSettingsLookup.Unregister(this);
        }
#endif
    }
}
