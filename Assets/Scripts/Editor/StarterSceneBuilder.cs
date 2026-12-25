using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.PackageManager.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace HumanAfterAll.EditorTools
{
    /// <summary>Adds the "Human After All" menu, which builds the Quest 2 test scene.</summary>
    public static class StarterSceneBuilder
    {
        const string Title = "Human After All";
        const string ToolkitPackage = "com.unity.xr.interaction.toolkit";
        const string RigName = "XR Origin (XR Rig)";
        const string ScenePath = "Assets/Scenes/GrabAndGaze.unity";

        [MenuItem("Human After All/1. Import XR Rig")]
        static void ImportRig()
        {
            if (FindRig() != null)
            {
                EditorUtility.DisplayDialog(Title, "The XR rig is already imported. Run step 2.", "OK");
                return;
            }

            var sample = Sample.FindByPackage(ToolkitPackage, null)
                .FirstOrDefault(s => s.displayName == "Starter Assets");
            if (string.IsNullOrEmpty(sample.displayName) || !sample.Import())
            {
                Debug.LogError("Could not import Starter Assets. Import it from Window > Package Manager > " +
                               "XR Interaction Toolkit > Samples.");
                return;
            }

            AssetDatabase.Refresh();
            Debug.Log("XR rig imported. When Unity finishes compiling, run Human After All > 2. Build Test Scene.");
        }

        [MenuItem("Human After All/2. Build Test Scene")]
        static void BuildScene()
        {
            var rigPrefab = FindRig();
            if (rigPrefab == null)
            {
                EditorUtility.DisplayDialog(Title, "Run step 1 first to import the XR rig.", "OK");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
                !EditorUtility.DisplayDialog(Title, ScenePath + " already exists. Replace it?", "Replace", "Cancel"))
                return;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var light = new GameObject("Sun").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            GameObject.CreatePrimitive(PrimitiveType.Plane).name = "Floor";

            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "Table";
            table.transform.position = new Vector3(0f, 0.4f, 0.7f);
            table.transform.localScale = new Vector3(1.2f, 0.8f, 0.4f);

            AddObject(PrimitiveType.Cube, -0.35f);
            AddObject(PrimitiveType.Sphere, 0f);
            AddObject(PrimitiveType.Cube, 0.35f);

            var rig = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab, scene);
            var head = rig.GetComponentInChildren<Camera>(true);
            if (head == null)
            {
                Debug.LogError("The XR rig has no camera, so the scene was not saved.");
                return;
            }
            head.gameObject.AddComponent<HeadGaze>();

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError("Could not save " + ScenePath);
                return;
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            ApplyQuestPlayerSettings();
            Debug.Log("Built " + ScenePath);
        }

        static void AddObject(PrimitiveType shape, float x)
        {
            var item = GameObject.CreatePrimitive(shape);
            item.name = "Responsive " + shape;
            item.transform.position = new Vector3(x, 0.9f, 0.7f);
            item.transform.localScale = Vector3.one * 0.15f;
            item.AddComponent<XRGrabInteractable>().useDynamicAttach = true;
            item.AddComponent<GazeResponder>();
        }

        static void ApplyQuestPlayerSettings()
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.humanafterall.starter");
        }

        static GameObject FindRig()
        {
            return AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => System.IO.Path.GetFileNameWithoutExtension(path) == RigName)
                .Select(AssetDatabase.LoadAssetAtPath<GameObject>)
                .FirstOrDefault();
        }
    }
}
