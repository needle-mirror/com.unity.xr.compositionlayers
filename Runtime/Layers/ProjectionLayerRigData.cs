using Unity.XR.CompositionLayers.Extensions;
using UnityEditor;
using UnityEngine;
using System;

namespace Unity.XR.CompositionLayers.Layers
{
    /// <summary>
    /// Projection rig layer type for full screen rendering of a texture composition layer.
    /// </summary>
    [Serializable]
    [CompositionLayerData(
        Provider = "Unity",
        Name = "Projection Layer Eye Rig",
        IconPath = CompositionLayerConstants.IconPath,
        InspectorIcon = "LayerEyeColor",
        ListViewIcon = "LayerEye",
        Description = "Projection Layer Eye Rig",
        SuggestedExtensionTypes = new Type[] { }
    )]
    public class ProjectionLayerRigData : LayerData
    {
#if UNITY_EDITOR
        /// <summary>
        /// Undoes what creating the rig did to <paramref name="layer"/>, recorded in the current undo group.
        /// </summary>
        internal void RemoveFromLayer(CompositionLayer layer)
        {
            var undoName = Undo.GetCurrentGroupName();
            var rigTransform = layer.transform;
            var leftCamera = GetChildCamera(rigTransform, 0);
            var rightCamera = GetChildCamera(rigTransform, 1);
            DestroyCamera(leftCamera);
            DestroyCamera(rightCamera);

            var texturesExtension = layer.GetComponent<TexturesExtension>();
            if (texturesExtension != null)
            {
                // RecordObject does not track hideFlags.
                Undo.RegisterCompleteObjectUndo(texturesExtension, undoName);
                texturesExtension.LeftTexture = null;
                texturesExtension.RightTexture = null;
                texturesExtension.hideFlags = HideFlags.None;
            }

            Undo.RecordObject(layer.gameObject, undoName);
            layer.gameObject.layer = 0;
        }

        // The rig's cameras are its first two children.
        static Camera GetChildCamera(Transform rigTransform, int index)
        {
            return index < rigTransform.childCount ? rigTransform.GetChild(index).GetComponent<Camera>() : null;
        }

        static void DestroyCamera(Camera camera)
        {
            if (camera != null)
                Undo.DestroyObjectImmediate(camera.gameObject);
        }
#endif
    }
}
