using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Claude.UI
{
    public class MainMenu : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject missionSelectPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject creditsPanel;

        [Header("Mission Buttons")]
        [SerializeField] private MissionInfo[] missions;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 1f;
            ShowPanel(mainPanel);
        }

        private void ShowPanel(GameObject panel)
        {
            mainPanel?.SetActive(panel == mainPanel);
            missionSelectPanel?.SetActive(panel == missionSelectPanel);
            settingsPanel?.SetActive(panel == settingsPanel);
            creditsPanel?.SetActive(panel == creditsPanel);
        }

        public void OnCampaignClicked()
        {
            ShowPanel(missionSelectPanel);
        }

        public void OnSettingsClicked()
        {
            ShowPanel(settingsPanel);
        }

        public void OnCreditsClicked()
        {
            ShowPanel(creditsPanel);
        }

        public void OnBackClicked()
        {
            ShowPanel(mainPanel);
        }

        public void OnQuitClicked()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        public void LoadMission(int index)
        {
            if (index >= 0 && index < missions.Length)
                SceneManager.LoadScene(missions[index].sceneName);
        }
    }

    [System.Serializable]
    public class MissionInfo
    {
        public string missionName;
        public string sceneName;
        public string description;
        public Sprite thumbnail;
        public bool isUnlocked = true;
    }
}
