using System;

namespace Unity.XR.CompositionLayers.Rendering.Editor
{
    /// <summary>
    /// Obsolete. Not intended for use outside the Composition Layers package.
    /// </summary>
    [Obsolete("MirrorViewRendererEditor is not intended for use outside the Composition Layers package and is no " +
        "longer supported as of Composition Layers 7.0.0-pre.2.", true)]
    public class MirrorViewRendererEditor : UnityEditor.Editor
    {
        /// <summary>
        /// Obsolete. Draws the default inspector.
        /// </summary>
        public override void OnInspectorGUI() => base.OnInspectorGUI();
    }
}
