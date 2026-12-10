using System;
using NUnit.Framework;
using UnityEditor.XR.CompositionLayers.Editor.ProjectValidation;

namespace Unity.XR.CompositionLayers.Tests.Editor
{
    // Covers the test-only skip of the automatic Project Validation window. The reason is on IsRunningCommandLineTests.
    class ValidationWindowTests
    {
        const string k_ProjectPathArgument = "-projectPath";
        const string k_ProjectPath = "MyProject";

        [TestCase("-runTests", true)]
        [TestCase("-RUNTESTS", true)]
        [TestCase("-batchmode", false)]
        [TestCase("-runTestsSuffix", false)]
        public void IsRunningCommandLineTests_MatchesRunTestsArgument(string argument, bool expected)
        {
            var arguments = new[] { "Unity.exe", k_ProjectPathArgument, k_ProjectPath, argument };

            Assert.AreEqual(expected, CompositionLayerValidationRuleRegistration.IsRunningCommandLineTests(arguments));
        }

        [Test]
        public void IsRunningCommandLineTests_NoArguments_IsFalse()
        {
            Assert.IsFalse(CompositionLayerValidationRuleRegistration.IsRunningCommandLineTests(Array.Empty<string>()));
        }
    }
}
