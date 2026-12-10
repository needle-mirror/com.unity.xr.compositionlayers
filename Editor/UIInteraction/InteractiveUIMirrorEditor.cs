#if !UNITY_XR_INTERACTION_TOOLKIT_3_6_1_OR_NEWER && UNITY_EDITOR
using System;

namespace Unity.XR.CompositionLayers.UIInteraction.Editor
{
    /// <summary>
    /// Obsolete. Not intended for use outside the Composition Layers package.
    /// </summary>
    [Obsolete("InteractiveUIMirrorEditor is not intended for use outside the Composition Layers package and is no " +
        "longer supported as of Composition Layers 7.0.0-pre.2.", true)]
    public class InteractiveUIMirrorEditor : UnityEditor.Editor
    {
        /// <summary>
        /// Obsolete. Prompts users to install the XR Interaction Toolkit, or to upgrade it when an older version is
        /// installed.
        /// </summary>
        public static void InstallXRIPackage() => InteractableUIMirrorInspector.InstallXRIPackage();

        /// <summary>
        /// Obsolete. Draws the default inspector.
        /// </summary>
        public override void OnInspectorGUI() => base.OnInspectorGUI();
    }
}
#endif

#if UNITY_XR_INTERACTION_TOOLKIT_3_6_1_OR_NEWER && UNITY_EDITOR
using System;

namespace Unity.XR.CompositionLayers.UIInteraction.Editor
{
    /// <summary>
    /// Obsolete. Not intended for use outside the Composition Layers package.
    /// </summary>
    [Obsolete("InteractableUIMirrorResolutionEditor is not intended for use outside the Composition Layers package " +
        "and is no longer supported as of Composition Layers 7.0.0-pre.2.", true)]
    public class InteractableUIMirrorResolutionEditor : UnityEditor.Editor
    {
        /// <summary>
        /// Obsolete. Returns the default value.
        /// </summary>
        /// <returns>The default value.</returns>
        public override bool RequiresConstantRepaint() => base.RequiresConstantRepaint();

        /// <summary>
        /// Obsolete. Draws the default inspector.
        /// </summary>
        public override void OnInspectorGUI() => base.OnInspectorGUI();
    }
}
#endif
