using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace Claude.UI
{
    public class KillFeed : MonoBehaviour
    {
        public static KillFeed Instance { get; private set; }

        [SerializeField] private Transform feedParent;
        [SerializeField] private GameObject feedEntryPrefab;
        [SerializeField] private float displayDuration = 5f;
        [SerializeField] private int maxEntries = 5;

        private void Awake()
        {
            Instance = this;
        }

        public void AddKillEntry(string killer, string victim, string weapon)
        {
            if (feedEntryPrefab == null || feedParent == null) return;

            // Trim old entries
            while (feedParent.childCount >= maxEntries)
                Destroy(feedParent.GetChild(0).gameObject);

            var entry = Instantiate(feedEntryPrefab, feedParent);
            var text = entry.GetComponentInChildren<Text>();
            if (text != null)
                text.text = $"{killer} [{weapon}] {victim}";

            StartCoroutine(RemoveAfterDelay(entry, displayDuration));
        }

        private IEnumerator RemoveAfterDelay(GameObject entry, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (entry != null) Destroy(entry);
        }
    }
}
