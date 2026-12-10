using System;
using UnityEngine.UIElements;

namespace Unity.XR.CompositionLayers.Editor
{
    /// <summary>
    /// Obsolete. Not intended for use outside the Composition Layers package.
    /// </summary>
    [Obsolete("CompositionLayersRuntimeSettingsEditor is not intended for use outside the Composition Layers package " +
        "and is no longer supported as of Composition Layers 7.0.0-pre.2.", true)]
    public class CompositionLayersRuntimeSettingsEditor : UnityEditor.Editor
    {
        /// <summary>
        /// Obsolete. Returns the default inspector.
        /// </summary>
        /// <returns>The default inspector.</returns>
        public override VisualElement CreateInspectorGUI() => base.CreateInspectorGUI();

        /// <summary>
        /// Obsolete. Draws the default inspector.
        /// </summary>
        public override void OnInspectorGUI() => base.OnInspectorGUI();
    }
}
