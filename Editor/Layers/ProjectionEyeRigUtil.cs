using System;
using UnityEditor;
using UnityEngine;

namespace Unity.XR.CompositionLayers.Layers.Editor
{
    /// <summary>
    /// Obsolete. Not intended for use outside the Composition Layers package.
    /// </summary>
    [Obsolete("ProjectionEyeRigUtil is not intended for use outside the Composition Layers package and is no longer " +
        "supported as of Composition Layers 7.0.0-pre.2.", true)]
    public class ProjectionEyeRigUtil : EditorWindow
    {
        /// <summary>
        /// Obsolete. Shows the window for creating a projection eye rig.
        /// </summary>
        /// <param name="obj">The GameObject of the projection layer.</param>
        public static void ShowWindow(GameObject obj) => ProjectionEyeRigWindow.ShowWindow(obj);

        /// <summary>
        /// Obsolete. Closes the window for creating a projection eye rig.
        /// </summary>
        public static void CloseWindow() => ProjectionEyeRigWindow.CloseWindow();
    }
}
