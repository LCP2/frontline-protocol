using UnityEngine;

namespace Claude.GameManagement
{
    public class SettingsManager : MonoBehaviour
    {
        public static SettingsManager Instance { get; private set; }

        public float MouseSensitivity { get; set; } = 2f;
        public float MasterVolume { get; set; } = 1f;
        public float FieldOfView { get; set; } = 60f;
        public bool InvertY { get; set; }
        public int QualityLevel { get; set; } = 2;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSettings();
        }

        public void LoadSettings()
        {
            MouseSensitivity = PlayerPrefs.GetFloat("Sensitivity", 2f);
            MasterVolume = PlayerPrefs.GetFloat("Volume", 1f);
            FieldOfView = PlayerPrefs.GetFloat("FOV", 60f);
            InvertY = PlayerPrefs.GetInt("InvertY", 0) == 1;
            QualityLevel = PlayerPrefs.GetInt("Quality", 2);

            ApplySettings();
        }

        public void SaveSettings()
        {
            PlayerPrefs.SetFloat("Sensitivity", MouseSensitivity);
            PlayerPrefs.SetFloat("Volume", MasterVolume);
            PlayerPrefs.SetFloat("FOV", FieldOfView);
            PlayerPrefs.SetInt("InvertY", InvertY ? 1 : 0);
            PlayerPrefs.SetInt("Quality", QualityLevel);
            PlayerPrefs.Save();
        }

        public void ApplySettings()
        {
            AudioListener.volume = MasterVolume;
            QualitySettings.SetQualityLevel(QualityLevel);
            if (Camera.main != null) Camera.main.fieldOfView = FieldOfView;
        }
    }
}
