using Unity.XR.CoreUtils.Editor;

namespace UnityEditor.XR.CompositionLayers.Editor.ProjectValidation
{
    /// <summary>
    /// Project validation rule class for composition layer package.
    /// </summary>
    class CompositionLayerValidationRule : BuildValidationRule
    {
        /// <summary>
        /// Used to Determine which Build Target to display the Validation Rules for.
        /// Unknown is used to display the rules for all Build Targets.
        /// </summary>
        internal BuildTargetGroup buildTargetGroup = BuildTargetGroup.Unknown;

        /// <summary>
        /// Whether the rule is hidden while the composition layer manager is not running.
        /// </summary>
        internal bool requiresActiveManager = true;
    }
}
