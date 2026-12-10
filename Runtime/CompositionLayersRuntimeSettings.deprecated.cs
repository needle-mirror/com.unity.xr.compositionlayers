using System;
using Unity.XR.CompositionLayers.Layers;
using UnityEngine;

namespace Unity.XR.CompositionLayers
{
    public partial class CompositionLayersRuntimeSettings
    {
        /// <summary>
        /// Obsolete. Configure the settings in Project Settings instead.
        /// </summary>
        [Obsolete("Instance is no longer supported as of Composition Layers 7.0.0-pre.2. Configure the settings in " +
            "Project Settings > XR Plug-in Management > Composition Layers.", true)]
        public static CompositionLayersRuntimeSettings Instance => RuntimeSettingsLookup.Current;

        /// <summary>
        /// Obsolete. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#emulation-in-standalone).
        /// </summary>
        [Obsolete("EmulationInStandalone is no longer supported as of Composition Layers 7.0.0-pre.2. The Emulation " +
            "In Standalone setting keeps working. To keep layers out of standalone players without an XR display, " +
            "deactivate them instead.", true)]
        public bool EmulationInStandalone => m_EmulationInStandalone;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("PassthroughSplashScreenEnabled is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public static bool PassthroughSplashScreenEnabled
        {
            get
            {
                var settings = RuntimeSettingsLookup.Current;
                return settings.IsSplashScreenEnabled &&
                    settings.SplashScreenBackgroundType == SplashBackgroundType.Passthrough;
            }
        }

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("EnableSplashScreen is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public bool EnableSplashScreen => IsSplashScreenEnabled;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("SplashImage is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public Texture SplashImage => SplashScreenImage;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("BackgroundType is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public SplashBackgroundType BackgroundType => SplashScreenBackgroundType;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("BackgroundColor is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public Color BackgroundColor => SplashScreenBackgroundColor;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("SplashDuration is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public float SplashDuration => SplashScreenDuration;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("FadeInDuration is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public float FadeInDuration => SplashScreenFadeInDuration;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("FadeOutDuration is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public float FadeOutDuration => SplashScreenFadeOutDuration;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("FollowSpeed is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public float FollowSpeed => SplashScreenFollowSpeed;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("FollowDistance is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public float FollowDistance => SplashScreenFollowDistance;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("LockToHorizon is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public bool LockToHorizon => IsSplashScreenLockedToHorizon;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("LayerType is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public Layer LayerType => SplashScreenLayerType;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("QuadLayerData is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public QuadLayerData QuadLayerData => SplashScreenQuadLayerData;

        /// <summary>
        /// Obsolete. Configure the splash screen settings in Project Settings instead. For more information, refer to
        /// [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0#splash-screen-api).
        /// </summary>
        [Obsolete("CylinderLayerData is no longer supported as of Composition Layers 7.0.0-pre.2. " +
            "It has no replacement. Configure the splash screen settings in Project Settings > XR Plug-in " +
            "Management > Composition Layers.", true)]
        public CylinderLayerData CylinderLayerData => SplashScreenCylinderLayerData;
    }
}
