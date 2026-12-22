using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TestUnity.Editor
{
    /// <summary>
    /// Headless build entry points invoked via -executeMethod from local Docker or GitHub Actions.
    /// </summary>
    public static class BuildScript
    {
        private const string MainScenePath = "Assets/Scenes/Main.unity";

        public static void CreateDemoScene()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(MainScenePath) ?? "Assets/Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Ground
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(3f, 1f, 3f);
            SetColor(ground, new Color(0.18f, 0.22f, 0.26f));

            // Player
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Cube);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1f, 0f);
            SetColor(player, new Color(0.20f, 0.72f, 0.95f));
            var rb = player.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotation;

            // Target cube to collect
            GameObject target = GameObject.CreatePrimitive(PrimitiveType.Cube);
            target.name = "Target";
            target.transform.position = new Vector3(4f, 1.1f, 4f);
            target.transform.localScale = Vector3.one * 0.8f;
            SetColor(target, new Color(1.0f, 0.65f, 0.15f));
            var targetCollider = target.GetComponent<Collider>();
            if (targetCollider != null) targetCollider.isTrigger = true;

            var controller = player.AddComponent<DemoController>();
            controller.targetSpinner = target.transform;

            // Directional light
            GameObject lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            // Camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.10f, 0.14f);
            camGo.transform.position = new Vector3(0f, 10f, -12f);
            camGo.transform.LookAt(Vector3.zero);
            camGo.AddComponent<AudioListener>();

            EditorSceneManager.SaveScene(scene, MainScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log($"[BuildScript] Created demo scene at {MainScenePath}");
        }

        public static void BuildWebGL()
        {
            EnsureScene();
            Build(BuildTarget.WebGL, "Builds/WebGL");
        }

        public static void BuildLinux()
        {
            EnsureScene();
            Build(BuildTarget.StandaloneLinux64, "Builds/Linux/TestUnity.x86_64");
        }

        public static void BuildWindows()
        {
            EnsureScene();
            Build(BuildTarget.StandaloneWindows64, "Builds/Windows/TestUnity.exe");
        }

        private static void EnsureScene()
        {
            if (!File.Exists(MainScenePath))
            {
                CreateDemoScene();
            }
            else if (EditorBuildSettings.scenes == null || EditorBuildSettings.scenes.Length == 0)
            {
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScenePath, true) };
            }
        }

        private static void Build(BuildTarget target, string locationPathName)
        {
            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = locationPathName,
                target = target,
                options = BuildOptions.None
            };

            Debug.Log($"[BuildScript] Building {target} -> {locationPathName} ({scenes.Length} scene(s))");
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"[BuildScript] Build failed: {summary.result} (errors: {summary.totalErrors})");
            }

            Debug.Log($"[BuildScript] Build succeeded: {summary.totalSize} bytes in {summary.totalTime.TotalSeconds:F1}s");
        }

        private static void SetColor(GameObject go, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null) return;
            Shader shader = Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Diffuse");
            if (shader == null) return;

            Directory.CreateDirectory("Assets/Materials");
            string matPath = $"Assets/Materials/{go.name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(shader) { color = color };
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.color = color;
                EditorUtility.SetDirty(mat);
            }
            renderer.sharedMaterial = mat;
        }
    }
}
