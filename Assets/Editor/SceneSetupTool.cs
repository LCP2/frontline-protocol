using UnityEngine;
using UnityEditor;

namespace Claude.Editor
{
    public class SceneSetupTool : EditorWindow
    {
        [MenuItem("Claude/Setup Combat Scene")]
        public static void SetupCombatScene()
        {
            // --- Player ---
            var player = new GameObject("Player");
            player.tag = "Player";
            player.layer = LayerMask.NameToLayer("Default");

            var cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0, 1f, 0);

            player.AddComponent<Player.PlayerController>();
            player.AddComponent<Player.PlayerHealth>();
            player.AddComponent<Player.PlayerInteraction>();
            player.AddComponent<Player.CameraRecoil>();

            // Camera holder
            var camHolder = new GameObject("CameraHolder");
            camHolder.transform.SetParent(player.transform);
            camHolder.transform.localPosition = new Vector3(0, 1.7f, 0);

            var cam = camHolder.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.nearClipPlane = 0.1f;
            cam.fieldOfView = 60f;
            camHolder.AddComponent<AudioListener>();

            // Weapon holder
            var weaponHolder = new GameObject("WeaponHolder");
            weaponHolder.transform.SetParent(camHolder.transform);
            weaponHolder.transform.localPosition = new Vector3(0.2f, -0.15f, 0.5f);
            var wm = weaponHolder.AddComponent<Weapons.WeaponManager>();

            // Grenade throw point
            var throwPoint = new GameObject("ThrowPoint");
            throwPoint.transform.SetParent(camHolder.transform);
            throwPoint.transform.localPosition = new Vector3(0, 0, 1f);

            player.transform.position = new Vector3(0, 1, 0);

            // --- Ground ---
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(20, 1, 20);
            ground.isStatic = true;

            // --- Lighting ---
            var light = new GameObject("Directional Light");
            var lightComp = light.AddComponent<Light>();
            lightComp.type = LightType.Directional;
            lightComp.intensity = 1.2f;
            lightComp.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);

            // --- Managers ---
            var managers = new GameObject("--- MANAGERS ---");

            var gmObj = new GameObject("GameManager");
            gmObj.transform.SetParent(managers.transform);
            gmObj.AddComponent<GameManagement.GameManager>();

            var smObj = new GameObject("ScoreManager");
            smObj.transform.SetParent(managers.transform);
            smObj.AddComponent<GameManagement.ScoreManager>();

            var moObj = new GameObject("MissionObjective");
            moObj.transform.SetParent(managers.transform);
            moObj.AddComponent<GameManagement.MissionObjective>();

            var imObj = new GameObject("ImpactManager");
            imObj.transform.SetParent(managers.transform);
            imObj.AddComponent<Weapons.ImpactManager>();

            var amObj = new GameObject("AudioManager");
            amObj.transform.SetParent(managers.transform);
            amObj.AddComponent<Audio.AudioManager>();

            // --- Cover objects ---
            var environment = new GameObject("--- ENVIRONMENT ---");

            for (int i = 0; i < 8; i++)
            {
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = $"CoverWall_{i}";
                wall.transform.SetParent(environment.transform);
                wall.transform.position = new Vector3(
                    Random.Range(-30f, 30f),
                    1.5f,
                    Random.Range(-30f, 30f)
                );
                wall.transform.localScale = new Vector3(
                    Random.Range(2f, 6f),
                    Random.Range(1.5f, 3f),
                    0.5f
                );
                wall.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                wall.isStatic = true;
            }

            // --- Spawn points ---
            var spawnParent = new GameObject("--- SPAWN POINTS ---");
            for (int i = 0; i < 6; i++)
            {
                var sp = new GameObject($"SpawnPoint_{i}");
                sp.transform.SetParent(spawnParent.transform);
                sp.transform.position = new Vector3(
                    Random.Range(-40f, 40f),
                    0,
                    Random.Range(-40f, 40f)
                );
            }

            Debug.Log("Claude FPS: Combat scene setup complete!");
            EditorUtility.DisplayDialog("Claude FPS", "Combat scene has been set up!\n\nRemember to:\n- Bake NavMesh for enemy AI\n- Create weapon prefabs with WeaponData\n- Add enemy prefabs to the spawner\n- Set up UI Canvas with HUDManager", "OK");
        }

        [MenuItem("Claude/Setup Main Menu Scene")]
        public static void SetupMainMenuScene()
        {
            var canvas = new GameObject("Canvas");
            var canvasComp = canvas.AddComponent<Canvas>();
            canvasComp.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            canvas.AddComponent<UI.MainMenu>();

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            var cam = new GameObject("Camera");
            cam.AddComponent<Camera>();
            cam.tag = "MainCamera";

            Debug.Log("Claude FPS: Main menu scene setup complete!");
        }
    }
}
