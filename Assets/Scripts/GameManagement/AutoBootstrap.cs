using UnityEngine;
using UnityEngine.SceneManagement;

namespace Claude.GameManagement
{
    /// <summary>
    /// Automatically sets up the game scene at runtime if key objects are missing.
    /// Attach to a GameObject in every scene or rely on RuntimeInitializeOnLoadMethod.
    /// </summary>
    public class AutoBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void OnBeforeSceneLoad()
        {
            // Create persistent managers
            if (GameManager.Instance == null)
            {
                var go = new GameObject("[GameManager]");
                go.AddComponent<GameManager>();
            }

            if (ScoreManager.Instance == null)
            {
                var go = new GameObject("[ScoreManager]");
                go.AddComponent<ScoreManager>();
            }

            if (SettingsManager.Instance == null)
            {
                var go = new GameObject("[SettingsManager]");
                go.AddComponent<SettingsManager>();
            }

            if (Audio.AudioManager.Instance == null)
            {
                var go = new GameObject("[AudioManager]");
                go.AddComponent<Audio.AudioManager>();
                var musicSrc = go.AddComponent<AudioSource>();
                musicSrc.playOnAwake = false;
                musicSrc.loop = true;
            }
        }
    }
}
