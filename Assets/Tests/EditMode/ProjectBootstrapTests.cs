#if UNITY_EDITOR
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TraceLastFrame.Editor;

namespace TraceLastFrame.Tests
{
    public sealed class ProjectBootstrapTests
    {
        [Test]
        public void BaselineSceneContainsChestMountedMainCameraAndWalkableFloor()
        {
            TraceBuild.GenerateBaseline();
            var scene = SceneManager.GetActiveScene();
            Assert.That(scene.IsValid(), Is.True);
            Assert.That(scene.path, Is.EqualTo(TraceBuild.ScenePath));
            Assert.That(Object.FindObjectOfType<Camera>(), Is.Not.Null);
            Assert.That(Object.FindObjectOfType<CharacterController>(), Is.Not.Null);
            Assert.That(GameObject.Find("Test Floor"), Is.Not.Null);
            Assert.That(EditorBuildSettings.scenes.Length, Is.GreaterThan(0));
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        [Test]
        public void AndroidIdentityAndLandscapeDefaultsAreConfiguredByBuild()
        {
            TraceBuild.ConfigurePlayer();
            Assert.That(PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android), Is.EqualTo("com.projecttrace.lastframe"));
            Assert.That(PlayerSettings.defaultInterfaceOrientation, Is.EqualTo(UIOrientation.LandscapeLeft));
        }
    }
}
#endif
