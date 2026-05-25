using UnityEngine;
using UnityEngine.UI;

namespace Claude.UI
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject settingsPanel;

        [Header("Settings")]
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider fovSlider;
        [SerializeField] private Text sensitivityValue;
        [SerializeField] private Text volumeValue;
        [SerializeField] private Text fovValue;

        private void Start()
        {
            pausePanel?.SetActive(false);
            settingsPanel?.SetActive(false);

            if (sensitivitySlider != null)
            {
                sensitivitySlider.value = PlayerPrefs.GetFloat("Sensitivity", 2f);
                sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
            }

            if (volumeSlider != null)
            {
                volumeSlider.value = PlayerPrefs.GetFloat("Volume", 1f);
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }

            if (fovSlider != null)
            {
                fovSlider.value = PlayerPrefs.GetFloat("FOV", 60f);
                fovSlider.onValueChanged.AddListener(OnFOVChanged);
            }
        }

        private void Update()
        {
            var gm = GameManagement.GameManager.Instance;
            if (gm == null) return;

            pausePanel?.SetActive(gm.IsPaused);
        }

        public void OnResumeClicked()
        {
            GameManagement.GameManager.Instance?.TogglePause();
        }

        public void OnRestartClicked()
        {
            GameManagement.GameManager.Instance?.RestartMission();
        }

        public void OnSettingsClicked()
        {
            settingsPanel?.SetActive(true);
        }

        public void OnSettingsBackClicked()
        {
            settingsPanel?.SetActive(false);
        }

        public void OnMainMenuClicked()
        {
            GameManagement.GameManager.Instance?.LoadMainMenu();
        }

        public void OnQuitClicked()
        {
            GameManagement.GameManager.Instance?.QuitGame();
        }

        private void OnSensitivityChanged(float value)
        {
            PlayerPrefs.SetFloat("Sensitivity", value);
            if (sensitivityValue != null) sensitivityValue.text = value.ToString("F1");

            var player = FindFirstObjectByType<Player.PlayerController>();
            player?.SetSensitivity(value);
        }

        private void OnVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat("Volume", value);
            AudioListener.volume = value;
            if (volumeValue != null) volumeValue.text = (value * 100).ToString("F0") + "%";
        }

        private void OnFOVChanged(float value)
        {
            PlayerPrefs.SetFloat("FOV", value);
            if (Camera.main != null) Camera.main.fieldOfView = value;
            if (fovValue != null) fovValue.text = value.ToString("F0");
        }
    }
}
