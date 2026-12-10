using System.Collections.Generic;
using UnityEditor.PackageManager;
using System;
using Unity.XR.CompositionLayers.Services;
using Unity.XR.CoreUtils.Editor;
using Unity.Scripting.LifecycleManagement;

namespace UnityEditor.XR.CompositionLayers.Editor.ProjectValidation
{
    /// <summary>
    /// Registers the Composition Layers rules with Project Validation.
    /// </summary>
    static partial class CompositionLayerValidationRuleRegistration
    {
        [AutoStaticsCleanup]
        static HashSet<BuildTargetGroup> s_BuildTargetGroups =
            new((BuildTargetGroup[])Enum.GetValues(typeof(BuildTargetGroup)));

        internal const string CompositionLayersProjectValidationSettingsPath = "Project/XR Plug-in Management/Project Validation";

        internal static readonly string PackageId = "com.unity.xr.compositionlayers";

        const string k_RunTestsArgument = "-runTests";

        [InitializeOnLoadMethod]
        static void CompositionLayersProjectValidationCheck()
        {
            UnityEditor.PackageManager.Events.registeredPackages += (packageRegistrationEventArgs) =>
            {
                // In the Player Settings UI we have to delay the call one frame to let CompositionLayersSettings constructor to get initialized
                EditorApplication.delayCall += () =>
                {
                    if (HasXRPackageVersionChanged(packageRegistrationEventArgs)
                        && !IsRunningCommandLineTests(Environment.GetCommandLineArgs()))
                    {
                        ShowWindowIfIssuesExist();
                    }
                };
            };
            AddCompositionLayersValidationRules();
        }

        // Test-only behavior: command line test runs skip the automatic window, since no one reads it there. It was the
        // leading suspect when Integration Test - Windows hung at test start on older trunk builds (xr#1380), though
        // the hang didn't reproduce locally. If a similar hang comes up, start there.
        internal static bool IsRunningCommandLineTests(string[] commandLineArgs)
        {
            foreach (var argument in commandLineArgs)
            {
                if (string.Equals(argument, k_RunTestsArgument, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Checks if Composition Layers package version has changed or been updated
        /// </summary>
        private static bool HasXRPackageVersionChanged(PackageRegistrationEventArgs packageRegistrationEventArgs)
        {
            return ContainsPackage(packageRegistrationEventArgs.added)
                || ContainsPackage(packageRegistrationEventArgs.changedTo);
        }

        static bool ContainsPackage(IEnumerable<UnityEditor.PackageManager.PackageInfo> packages)
        {
            foreach (var package in packages)
            {
                if (package.name.Equals(PackageId))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Opens Project Validation Window to Display only Failed Composition Layers Validation Rules
        /// </summary>
        private static void ShowWindowIfIssuesExist()
        {
            List<CompositionLayerValidationRule> failures = new List<CompositionLayerValidationRule>();
            BuildTargetGroup activeBuildTargetGroup = BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget);
            CompositionLayerValidationRules.GetCurrentValidationIssues(failures, activeBuildTargetGroup);

            if (failures.Count > 0)
            {
                ShowWindow();
            }
        }

        /// <summary>
        /// Adds Composition Layers validation rules to the Project Validator
        /// </summary>
        static void AddCompositionLayersValidationRules()
        {
            foreach (var buildTargetGroup in s_BuildTargetGroups)
            {
                var issues = new List<CompositionLayerValidationRule>();
                CompositionLayerValidationRules.GetAllValidationIssues(issues, buildTargetGroup);

                var coreIssues = new List<BuildValidationRule>();
                foreach (var issue in issues)
                {
                    var rule = new BuildValidationRule
                    {
                        // Hides the rule rather than letting "Show all" list it as passed.
                        IsRuleEnabled = () => !issue.requiresActiveManager || CompositionLayerManager.ManagerActive,
                        CheckPredicate = issue.CheckPredicate,
                        Error = issue.Error,
                        FixIt = issue.FixIt,
                        FixItAutomatic = issue.FixItAutomatic,
                        FixItMessage = issue.FixItMessage,
                        HelpLink = issue.HelpLink,
                        HelpText = issue.HelpText,
                        Message = issue.Message,
                        Category = "CompositionLayers",
                        SceneOnlyValidation = false
                    };

                    coreIssues.Add(rule);
                }

                BuildValidator.AddRules(buildTargetGroup, coreIssues);
            }
        }

        /// <summary>
        /// Opens Project Validation Window
        /// </summary>
        private static void ShowWindow()
        {
            // Delay opening the window since sometimes other settings in the player settings provider redirect to the
            // project validation window causing serialized objects to be nullified
            EditorApplication.delayCall += () =>
            {
                SettingsService.OpenProjectSettings(CompositionLayersProjectValidationSettingsPath);
            };
        }
    }
}
