using UnityEngine;
using System.Collections;

namespace Claude.GameManagement
{
    public class Killstreak : MonoBehaviour
    {
        [Header("UAV (3 Kills)")]
        [SerializeField] private float uavDuration = 30f;

        [Header("Airstrike (5 Kills)")]
        [SerializeField] private GameObject airstrikeMarkerPrefab;
        [SerializeField] private float airstrikeDamage = 200f;
        [SerializeField] private float airstrikeRadius = 15f;

        [Header("Attack Helicopter (7 Kills)")]
        [SerializeField] private GameObject helicopterPrefab;
        [SerializeField] private float helicopterDuration = 45f;

        private bool uavAvailable;
        private bool airstrikeAvailable;
        private bool helicopterAvailable;
        private bool uavActive;

        public bool UAVAvailable => uavAvailable;
        public bool AirstrikeAvailable => airstrikeAvailable;
        public bool HelicopterAvailable => helicopterAvailable;
        public bool UAVActive => uavActive;

        private void Start()
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.OnKillStreakChanged += OnStreakChanged;
        }

        private void Update()
        {
            // Activate killstreaks with number keys
            if (uavAvailable && Input.GetKeyDown(KeyCode.Alpha3))
                ActivateUAV();

            if (airstrikeAvailable && Input.GetKeyDown(KeyCode.Alpha4))
                ActivateAirstrike();

            if (helicopterAvailable && Input.GetKeyDown(KeyCode.Alpha5))
                ActivateHelicopter();
        }

        private void OnStreakChanged(int streak)
        {
            if (streak >= 3 && !uavAvailable) uavAvailable = true;
            if (streak >= 5 && !airstrikeAvailable) airstrikeAvailable = true;
            if (streak >= 7 && !helicopterAvailable) helicopterAvailable = true;
        }

        private void ActivateUAV()
        {
            uavAvailable = false;
            StartCoroutine(UAVRoutine());
        }

        private IEnumerator UAVRoutine()
        {
            uavActive = true;
            Debug.Log("UAV Active - Enemy positions revealed on minimap");

            // Reveal enemies on minimap
            var enemies = FindObjectsByType<Enemy.EnemyAI>(FindObjectsSortMode.None);
            foreach (var enemy in enemies)
            {
                // In full implementation: add minimap icons to enemies
            }

            yield return new WaitForSeconds(uavDuration);
            uavActive = false;
            Debug.Log("UAV offline");
        }

        private void ActivateAirstrike()
        {
            airstrikeAvailable = false;
            StartCoroutine(AirstrikeRoutine());
        }

        private IEnumerator AirstrikeRoutine()
        {
            Debug.Log("Airstrike incoming! Click to designate target.");

            // Wait for player click to designate target
            while (!Input.GetMouseButtonDown(2)) // Middle click
                yield return null;

            if (Camera.main != null)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 500f))
                {
                    yield return new WaitForSeconds(2f); // Delay before impact

                    // Deal area damage
                    Collider[] targets = Physics.OverlapSphere(hit.point, airstrikeRadius);
                    foreach (var target in targets)
                    {
                        var damageable = target.GetComponentInParent<Weapons.IDamageable>();
                        float dist = Vector3.Distance(hit.point, target.transform.position);
                        float dmg = airstrikeDamage * (1f - dist / airstrikeRadius);
                        damageable?.TakeDamage(Mathf.Max(0, dmg), hit.point, Vector3.up);
                    }

                    Debug.Log("Airstrike complete!");
                }
            }
        }

        private void ActivateHelicopter()
        {
            helicopterAvailable = false;
            StartCoroutine(HelicopterRoutine());
        }

        private IEnumerator HelicopterRoutine()
        {
            Debug.Log("Attack Helicopter deployed!");

            if (helicopterPrefab != null)
            {
                var heli = Instantiate(helicopterPrefab, transform.position + Vector3.up * 50f, Quaternion.identity);
                yield return new WaitForSeconds(helicopterDuration);
                Destroy(heli);
            }
            else
            {
                // Simplified: just damage random enemies over time
                float elapsed = 0;
                while (elapsed < helicopterDuration)
                {
                    var enemies = FindObjectsByType<Enemy.EnemyAI>(FindObjectsSortMode.None);
                    if (enemies.Length > 0)
                    {
                        var target = enemies[Random.Range(0, enemies.Length)];
                        if (!target.IsDead)
                            target.TakeDamage(50f, target.transform.position, Vector3.down);
                    }
                    yield return new WaitForSeconds(2f);
                    elapsed += 2f;
                }
            }

            Debug.Log("Attack Helicopter returning to base");
        }

        private void OnDestroy()
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.OnKillStreakChanged -= OnStreakChanged;
        }
    }
}
