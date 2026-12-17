#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

namespace TraceLastFrame.Editor
{
    public static class TraceBuild
    {
        public const string ScenePath = "Assets/Scenes/Prototype.unity";
        private const string PipelinePath = "Assets/Settings/TraceURP.asset";

        [MenuItem("TRACE/Generate baseline scene")]
        public static void GenerateBaseline()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/Settings");
            EnsurePipeline();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(.22f, .23f, .25f);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Test Floor"; floor.transform.position = new Vector3(0, -.15f, 0); floor.transform.localScale = new Vector3(20, .3f, 20);
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Test Back Wall"; wall.transform.position = new Vector3(0, 2, 8); wall.transform.localScale = new Vector3(20, 4, .25f);
            var sunObject = new GameObject("Key Light");
            var sun = sunObject.AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.1f; sunObject.transform.rotation = Quaternion.Euler(50, -30, 0);
            var player = new GameObject("Player - Chest Camera"); player.transform.position = new Vector3(0, .1f, -3);
            var cc = player.AddComponent<CharacterController>(); cc.height = 1.72f; cc.radius = .28f; cc.center = new Vector3(0, .86f, 0);
            var pivot = new GameObject("Chest Mount").transform; pivot.SetParent(player.transform, false); pivot.localPosition = new Vector3(0, 1.28f, .1f);
            var cameraObject = new GameObject("Body Camera"); cameraObject.tag = "MainCamera"; cameraObject.transform.SetParent(pivot, false);
            var camera = cameraObject.AddComponent<Camera>(); camera.fieldOfView = 92; camera.nearClipPlane = .03f;
            cameraObject.AddComponent<AudioListener>();
            var controller = player.AddComponent<TraceLastFrame.TracePlayerController>();
            var serialized = new SerializedObject(controller); serialized.FindProperty("cameraPivot").objectReferenceValue = pivot; serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        private static void EnsurePipeline()
        {
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                AssetDatabase.CreateAsset(asset, PipelinePath);
            }
            GraphicsSettings.defaultRenderPipeline = asset;
            QualitySettings.renderPipeline = asset;
        }

        private static string Version => System.Environment.GetEnvironmentVariable("TRACE_VERSION") ?? "0.0.0";
        private static string OutputRoot => System.Environment.GetEnvironmentVariable("TRACE_OUTPUT_DIR") ?? "Builds";

        public static void ConfigurePlayer()
        {
            PlayerSettings.activeInputHandler = PlayerSettings.ActiveInputHandling.InputSystem;
            PlayerSettings.companyName = "Project Trace";
            PlayerSettings.productName = "TRACE: LAST FRAME";
            PlayerSettings.bundleVersion = Version;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.projecttrace.lastframe");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.threadsSupport = false;
        }

        public static void BuildAndroid()
        {
            GenerateIfMissing(); ConfigurePlayer();
            var path = Path.Combine(OutputRoot, "Android", $"TRACE_LAST_FRAME_v{Version}_ANDROID.apk");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            PlayerSettings.Android.bundleVersionCode = int.TryParse(System.Environment.GetEnvironmentVariable("TRACE_BUILD_NUMBER"), out var code) ? code : 1;
            Build(path, BuildTarget.Android);
        }

        public static void BuildWebGL()
        {
            GenerateIfMissing(); ConfigurePlayer();
            var path = Path.Combine(OutputRoot, "WebGL", $"TRACE_LAST_FRAME_v{Version}_WEBGL");
            Directory.CreateDirectory(path);
            Build(path, BuildTarget.WebGL);
        }

        private static void GenerateIfMissing()
        {
            if (!File.Exists(ScenePath)) GenerateBaseline();
            else if (EditorBuildSettings.scenes.Length == 0) EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void Build(string path, BuildTarget target)
        {
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = path, target = target, options = BuildOptions.StrictMode });
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception($"{target} build failed: {report.summary.result}, errors={report.summary.totalErrors}");
            Debug.Log($"TRACE_BUILD_OK target={target} version={Version} path={path} size={report.summary.totalSize}");
        }
    }
}
#endif
