using UnityEngine;
using System.Collections.Generic;

namespace Claude.Weapons
{
    public class ImpactManager : MonoBehaviour
    {
        public static ImpactManager Instance { get; private set; }

        [System.Serializable]
        public class ImpactEffect
        {
            public string surfaceTag;
            public GameObject impactPrefab;
            public AudioClip[] impactSounds;
        }

        [SerializeField] private ImpactEffect[] impactEffects;
        [SerializeField] private GameObject defaultImpact;
        [SerializeField] private int maxDecals = 50;

        private Queue<GameObject> decalPool = new Queue<GameObject>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SpawnImpact(Vector3 position, Vector3 normal, string surfaceTag)
        {
            GameObject prefab = defaultImpact;
            AudioClip sound = null;

            if (impactEffects != null)
            {
                foreach (var effect in impactEffects)
                {
                    if (effect.surfaceTag == surfaceTag)
                    {
                        prefab = effect.impactPrefab ?? defaultImpact;
                        if (effect.impactSounds != null && effect.impactSounds.Length > 0)
                            sound = effect.impactSounds[Random.Range(0, effect.impactSounds.Length)];
                        break;
                    }
                }
            }

            if (prefab != null)
            {
                var impact = Instantiate(prefab, position + normal * 0.01f, Quaternion.LookRotation(normal));
                decalPool.Enqueue(impact);

                if (decalPool.Count > maxDecals)
                {
                    var old = decalPool.Dequeue();
                    if (old != null) Destroy(old);
                }

                Destroy(impact, 10f);
            }

            if (sound != null)
                AudioSource.PlayClipAtPoint(sound, position);
        }
    }
}
