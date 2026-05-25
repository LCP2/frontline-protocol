using UnityEngine;

namespace Claude.Environment
{
    public class ExplosiveBarrel : MonoBehaviour, Weapons.IDamageable
    {
        [SerializeField] private float health = 30f;
        [SerializeField] private float explosionRadius = 10f;
        [SerializeField] private float explosionDamage = 120f;
        [SerializeField] private float explosionForce = 500f;
        [SerializeField] private GameObject explosionEffect;
        [SerializeField] private AudioClip explosionSound;

        private float currentHealth;
        private bool hasExploded;

        private void Start()
        {
            currentHealth = health;
        }

        public void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (hasExploded) return;
            currentHealth -= damage;
            if (currentHealth <= 0) Explode();
        }

        private void Explode()
        {
            hasExploded = true;

            Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
            foreach (var hit in hits)
            {
                if (hit.gameObject == gameObject) continue;

                float dist = Vector3.Distance(transform.position, hit.transform.position);
                float dmgPercent = 1f - (dist / explosionRadius);

                var damageable = hit.GetComponentInParent<Weapons.IDamageable>();
                if (damageable != null && damageable != (Weapons.IDamageable)this)
                    damageable.TakeDamage(explosionDamage * dmgPercent, transform.position, (hit.transform.position - transform.position).normalized);

                var rb = hit.GetComponent<Rigidbody>();
                if (rb != null)
                    rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }

            if (explosionEffect != null)
                Destroy(Instantiate(explosionEffect, transform.position, Quaternion.identity), 5f);

            if (explosionSound != null)
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);

            Destroy(gameObject);
        }
    }
}
