using UnityEngine;
using System.Collections.Generic;

namespace Claude.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private int sfxPoolSize = 20;

        [Header("Music")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip combatMusic;
        [SerializeField] private AudioClip ambientMusic;
        [SerializeField] private float musicFadeSpeed = 1f;

        private List<AudioSource> sfxPool = new List<AudioSource>();
        private float targetMusicVolume = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeSFXPool();
        }

        private void InitializeSFXPool()
        {
            for (int i = 0; i < sfxPoolSize; i++)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                sfxPool.Add(source);
            }
        }

        private void Update()
        {
            if (musicSource != null)
                musicSource.volume = Mathf.MoveTowards(musicSource.volume, targetMusicVolume, musicFadeSpeed * Time.deltaTime);
        }

        public void PlaySFX(AudioClip clip, Vector3 position, float volume = 1f)
        {
            AudioSource.PlayClipAtPoint(clip, position, volume);
        }

        public void PlaySFX2D(AudioClip clip, float volume = 1f)
        {
            var source = GetAvailableSource();
            if (source != null && clip != null)
            {
                source.clip = clip;
                source.volume = volume;
                source.spatialBlend = 0f;
                source.Play();
            }
        }

        public void PlayMusic(AudioClip clip, bool fade = true)
        {
            if (musicSource == null) return;

            if (fade)
            {
                targetMusicVolume = 0f;
                // In a full implementation, you'd wait for fade then switch
            }

            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
            targetMusicVolume = PlayerPrefs.GetFloat("Volume", 1f) * 0.5f;
        }

        public void SwitchToCombatMusic()
        {
            if (combatMusic != null) PlayMusic(combatMusic);
        }

        public void SwitchToAmbientMusic()
        {
            if (ambientMusic != null) PlayMusic(ambientMusic);
        }

        private AudioSource GetAvailableSource()
        {
            foreach (var source in sfxPool)
            {
                if (!source.isPlaying) return source;
            }
            return sfxPool.Count > 0 ? sfxPool[0] : null;
        }
    }
}
