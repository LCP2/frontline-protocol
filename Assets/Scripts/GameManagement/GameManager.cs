using UnityEngine;
using UnityEngine.SceneManagement;

namespace Claude.GameManagement
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Settings")]
        [SerializeField] private float missionTimeLimit = 600f;
        [SerializeField] private bool useMissionTimer;

        private GameState currentState = GameState.Playing;
        private float missionTimer;
        private bool isPaused;

        public GameState CurrentState => currentState;
        public float MissionTimer => missionTimer;
        public bool IsPaused => isPaused;

        public enum GameState
        {
            MainMenu,
            Playing,
            Paused,
            MissionComplete,
            MissionFailed,
            GameOver
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            missionTimer = missionTimeLimit;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                TogglePause();

            if (currentState == GameState.Playing && useMissionTimer)
            {
                missionTimer -= Time.deltaTime;
                if (missionTimer <= 0)
                    FailMission();
            }
        }

        public void TogglePause()
        {
            if (currentState == GameState.Playing)
            {
                isPaused = true;
                currentState = GameState.Paused;
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else if (currentState == GameState.Paused)
            {
                isPaused = false;
                currentState = GameState.Playing;
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        public void CompleteMission()
        {
            currentState = GameState.MissionComplete;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void FailMission()
        {
            currentState = GameState.MissionFailed;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void RestartMission()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }

        public void QuitGame()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
