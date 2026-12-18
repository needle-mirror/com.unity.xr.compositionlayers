using Unity.XR.CompositionLayers.Layers;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEngine;

namespace Unity.XR.CompositionLayers
{
    /// <summary>
    /// Settings class for composition layer emulation in standalone.
    /// </summary>
    [ScriptableSettingsPath("Assets/CompositionLayers/UserSettings")]
    public class CompositionLayersRuntimeSettings : ScriptableSettings<CompositionLayersRuntimeSettings>
    {
        /// <summary>
        /// Gets the project's Composition Layers runtime settings.
        /// </summary>
        [System.Obsolete("Instance is obsolete as of Composition Layers 2.7.0 and will be removed in a future " +
            "release. It has no replacement. Configure the settings in the Inspector of the " +
            "CompositionLayersRuntimeSettings asset.")]
        public static new CompositionLayersRuntimeSettings Instance =>
            ScriptableSettings<CompositionLayersRuntimeSettings>.Instance;

        /// <summary>
        /// Returns true if the Splash Screen is enabled and the Background Type is set to Passthrough.
        /// </summary>
        [System.Obsolete("PassthroughSplashScreenEnabled is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public static bool PassthroughSplashScreenEnabled
        {
            get
            {
                var settings = ScriptableSettings<CompositionLayersRuntimeSettings>.Instance;
                return settings.m_EnableSplashScreen && settings.m_BackgroundType == SplashBackgroundType.Passthrough;
            }
        }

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

        [SerializeField]
        [Tooltip("Enable or disable emulation of composition layers in standalone builds when no XR provider is active or no headset connected.")]
        bool m_EmulationInStandalone = false;

        /// <summary>
        /// Gets a value indicating whether emulation of composition layers in standalone builds is enabled when no XR provider is active or no headset is connected.
        /// </summary>
        [System.Obsolete("EmulationInStandalone is obsolete as of Composition Layers 2.7.0 and will be removed in a " +
            "future release. The Emulation In Standalone setting keeps working until then. To keep layers out of " +
            "standalone players without an XR display after the removal, deactivate them instead.")]
        public bool EmulationInStandalone => m_EmulationInStandalone;

        internal bool IsEmulationInStandaloneEnabled => m_EmulationInStandalone;

        [Header("Composition Layer Splash Settings")]
        [SerializeField]
        [Tooltip("Enable or disable the splash screen.")]
        bool m_EnableSplashScreen = false;

        /// <summary>
        /// Gets a value indicating whether the splash screen is enabled.
        /// </summary>
        [System.Obsolete("EnableSplashScreen is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public bool EnableSplashScreen => m_EnableSplashScreen;

        internal bool IsSplashScreenEnabled => m_EnableSplashScreen;

        internal Texture SplashScreenImage => m_SplashImage;

        internal SplashBackgroundType SplashScreenBackgroundType => m_BackgroundType;

        internal Color SplashScreenBackgroundColor => m_BackgroundColor;

        internal float SplashScreenDuration => m_SplashDuration;

        internal float SplashScreenFadeInDuration => m_FadeInDuration;

        internal float SplashScreenFadeOutDuration => m_FadeOutDuration;

        internal float SplashScreenFollowSpeed => m_FollowSpeed;

        internal float SplashScreenFollowDistance => m_FollowDistance;

        internal bool IsSplashScreenLockedToHorizon => m_LockToHorizon;

        internal Layer SplashScreenLayerType => m_LayerType;

        internal QuadLayerData SplashScreenQuadLayerData => m_QuadLayerData;

        internal CylinderLayerData SplashScreenCylinderLayerData => m_CylinderLayerData;

        [Header("Style Settings")]
        [SerializeField]
        [Tooltip("Image to display on the splash screen.")]
        Texture m_SplashImage = null;

        /// <summary>
        /// Gets the image to display on the splash screen.
        /// </summary>
        [System.Obsolete("SplashImage is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public Texture SplashImage => m_SplashImage;

        [SerializeField]
        [Tooltip("Background type of the splash screen.")]
        SplashBackgroundType m_BackgroundType = SplashBackgroundType.SolidColor;

        /// <summary>
        /// Gets the background type of the splash screen.
        /// Solid color will use the background color, passthrough will show the passthrough layer.
        /// </summary>
        [System.Obsolete("BackgroundType is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public SplashBackgroundType BackgroundType => m_BackgroundType;

        [SerializeField]
        [Tooltip("Background color of the splash screen.")]
        Color m_BackgroundColor = new Color(0.1372549f, 0.1215686f, 0.1254902f, 1.0f);

        /// <summary>
        /// Gets the background color of the splash screen.
        /// </summary>
        [System.Obsolete("BackgroundColor is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public Color BackgroundColor => m_BackgroundColor;

        [Header("Duration Settings")]
        [SerializeField]
        [Tooltip("Duration of the splash screen.")]
        float m_SplashDuration = 3f;

        /// <summary>
        /// Gets the duration of the splash screen.
        /// </summary>
        [System.Obsolete("SplashDuration is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public float SplashDuration => m_SplashDuration;

        [SerializeField, Min(0.0f)]
        [Tooltip("Duration of the fade in.")]
        float m_FadeInDuration = 2.0f;

        /// <summary>
        /// Gets the duration of the fade-in effect.
        /// </summary>
        [System.Obsolete("FadeInDuration is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public float FadeInDuration => m_FadeInDuration;

        [SerializeField, Min(0.0f)]
        [Tooltip("Duration of the fade out.")]
        float m_FadeOutDuration = 1.0f;

        /// <summary>
        /// Gets the duration of the fade-out effect.
        /// </summary>
        [System.Obsolete("FadeOutDuration is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public float FadeOutDuration => m_FadeOutDuration;

        [Header("Follow Settings")]
        [SerializeField, Min(0.0f)]
        [Tooltip("Speed at which the layer lerps to the follow position.")]
        float m_FollowSpeed = 2.0f;

        /// <summary>
        /// Gets the speed at which the layer moves towards the follow position.
        /// </summary>
        [System.Obsolete("FollowSpeed is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public float FollowSpeed => m_FollowSpeed;

        [SerializeField]
        [Tooltip("Distance from the camera to the splash screen.")]
        float m_FollowDistance = 2.0f;

        /// <summary>
        /// Gets the distance from the camera to the splash screen.
        /// </summary>
        [System.Obsolete("FollowDistance is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public float FollowDistance => m_FollowDistance;

        [SerializeField]
        [Tooltip("Lock the splash screen to the horizon.")]
        bool m_LockToHorizon = true;

        /// <summary>
        /// Gets a value indicating whether the splash screen is locked to the horizon.
        /// </summary>
        [System.Obsolete("LockToHorizon is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public bool LockToHorizon => m_LockToHorizon;

        [Header("Layer Settings")]
        [SerializeField]
        Layer m_LayerType = Layer.Quad;

        /// <summary>
        /// Gets the type of layer used for the splash screen.
        /// </summary>
        [System.Obsolete("LayerType is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public Layer LayerType => m_LayerType;

        [SerializeField]
        QuadLayerData m_QuadLayerData = new QuadLayerData();

        /// <summary>
        /// Gets the data for the quad layer.
        /// </summary>
        [System.Obsolete("QuadLayerData is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public QuadLayerData QuadLayerData => m_QuadLayerData;

        [SerializeField]
        CylinderLayerData m_CylinderLayerData = new CylinderLayerData();

        /// <summary>
        /// Gets the data for the cylinder layer.
        /// </summary>
        [System.Obsolete("CylinderLayerData is obsolete as of Composition Layers 2.7.0 " +
            "and will be removed in a future release. It has no replacement. Configure the splash " +
            "screen settings in the Inspector of the CompositionLayersRuntimeSettings asset.")]
        public CylinderLayerData CylinderLayerData => m_CylinderLayerData;
    }
}
