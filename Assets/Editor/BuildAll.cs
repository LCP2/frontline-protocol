using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.AI;
using Unity.AI.Navigation;

namespace Claude.Editor
{
    public class BuildAll
    {
        [MenuItem("Claude/Build Everything")]
        public static void BuildEverything()
        {
            // --- 1. Build Combat Scene ---
            var combatScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Reuse SceneSetupTool logic
            SceneSetupTool.SetupCombatScene();

            // Add EnemySpawner with Grunt prefab and spawn points
            var spawnerObj = new GameObject("EnemySpawner");
            var spawner = spawnerObj.AddComponent<Enemy.EnemySpawner>();

            // Load Grunt prefab
            var gruntPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Grunt.prefab");

            // Find spawn points created by SetupCombatScene
            var spawnParent = GameObject.Find("--- SPAWN POINTS ---");
            Transform[] spawnPoints = null;
            if (spawnParent != null)
            {
                spawnPoints = new Transform[spawnParent.transform.childCount];
                for (int i = 0; i < spawnParent.transform.childCount; i++)
                    spawnPoints[i] = spawnParent.transform.GetChild(i);
            }

            // Assign via SerializedObject so private [SerializeField] fields are set
            var so = new SerializedObject(spawner);
            if (gruntPrefab != null)
            {
                var prefabsProp = so.FindProperty("enemyPrefabs");
                prefabsProp.arraySize = 1;
                prefabsProp.GetArrayElementAtIndex(0).objectReferenceValue = gruntPrefab;
            }
            if (spawnPoints != null)
            {
                var spawnProp = so.FindProperty("spawnPoints");
                spawnProp.arraySize = spawnPoints.Length;
                for (int i = 0; i < spawnPoints.Length; i++)
                    spawnProp.GetArrayElementAtIndex(i).objectReferenceValue = spawnPoints[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            // Instantiate one Grunt into the scene
            if (gruntPrefab != null)
            {
                var grunt = (GameObject)PrefabUtility.InstantiatePrefab(gruntPrefab);
                grunt.transform.position = new Vector3(10, 0, 10);
            }

            // Add NavMeshSurface to Ground and bake
            var ground = GameObject.Find("Ground");
            if (ground != null)
            {
                int groundLayer = LayerMask.NameToLayer("Ground");
                if (groundLayer >= 0) ground.layer = groundLayer;
                var surface = ground.AddComponent<NavMeshSurface>();
                surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
                surface.BuildNavMesh();
            }

            // Save combat scene
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(combatScene, "Assets/Scenes/Combat.unity");
            Debug.Log("Combat scene built and saved to Assets/Scenes/Combat.unity");

            // --- 2. Build Main Menu Scene ---
            var menuScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneSetupTool.SetupMainMenuScene();
            EditorSceneManager.SaveScene(menuScene, "Assets/Scenes/MainMenu.unity");
            Debug.Log("Main menu scene built and saved to Assets/Scenes/MainMenu.unity");

            // --- 3. Set Build Settings ---
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Combat.unity", true),
            };
            Debug.Log("Build settings updated: MainMenu (0), Combat (1)");

            // Refresh asset database
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("BuildEverything complete!");
        }
    }
}
