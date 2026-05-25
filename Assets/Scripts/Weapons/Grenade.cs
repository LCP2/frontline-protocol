using UnityEngine;
using System.Collections;

namespace Claude.Weapons
{
    [RequireComponent(typeof(Rigidbody))]
    public class Grenade : MonoBehaviour
    {
        [SerializeField] private float fuseTime = 3f;
        [SerializeField] private float explosionRadius = 8f;
        [SerializeField] private float maxDamage = 150f;
        [SerializeField] private float explosionForce = 700f;
        [SerializeField] private GameObject explosionEffectPrefab;
        [SerializeField] private AudioClip explosionSound;
        [SerializeField] private LayerMask damageLayer = (1 << 6) | (1 << 0); // Enemy + Default

        private bool hasExploded;

        private void Start()
        {
            StartCoroutine(FuseCountdown());
        }

        private IEnumerator FuseCountdown()
        {
            yield return new WaitForSeconds(fuseTime);
            Explode();
        }

        private void Explode()
        {
            if (hasExploded) return;
            hasExploded = true;

            // Damage and force
            Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, damageLayer);
            foreach (var hit in hits)
            {
                float distance = Vector3.Distance(transform.position, hit.transform.position);
                float damagePercent = 1f - (distance / explosionRadius);
                float damage = maxDamage * Mathf.Max(0, damagePercent);

                // Line of sight check
                Vector3 direction = (hit.transform.position - transform.position).normalized;
                if (Physics.Raycast(transform.position, direction, out RaycastHit rayHit, explosionRadius))
                {
                    if (rayHit.collider == hit)
                    {
                        var damageable = hit.GetComponentInParent<IDamageable>();
                        damageable?.TakeDamage(damage, transform.position, direction);
                    }
                }

                var rb = hit.GetComponent<Rigidbody>();
                if (rb != null)
                    rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }

            // Effects
            if (explosionEffectPrefab != null)
            {
                var effect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
                Destroy(effect, 5f);
            }

            if (explosionSound != null)
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);

            Destroy(gameObject);
        }
    }

    public class GrenadeThrow : MonoBehaviour
    {
        [SerializeField] private GameObject grenadePrefab;
        [SerializeField] private Transform throwPoint;
        [SerializeField] private float throwForce = 20f;
        [SerializeField] private int maxGrenades = 4;

        private int currentGrenades;

        private void Start()
        {
            currentGrenades = maxGrenades;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.G) && currentGrenades > 0)
                ThrowGrenade();
        }

        private void ThrowGrenade()
        {
            currentGrenades--;

            var grenade = Instantiate(grenadePrefab, throwPoint.position, throwPoint.rotation);
            var rb = grenade.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddForce(throwPoint.forward * throwForce, ForceMode.VelocityChange);
        }

        public int CurrentGrenades => currentGrenades;
        public int MaxGrenades => maxGrenades;
    }
}
