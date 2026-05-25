using UnityEngine;

namespace Claude.Environment
{
    public class Destructible : MonoBehaviour, Weapons.IDamageable
    {
        [SerializeField] private float health = 50f;
        [SerializeField] private GameObject destroyedVersion;
        [SerializeField] private AudioClip destroySound;
        [SerializeField] private GameObject destroyEffect;

        private float currentHealth;

        private void Start()
        {
            currentHealth = health;
        }

        public void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
        {
            currentHealth -= damage;

            if (currentHealth <= 0)
                Destroy();
        }

        private void Destroy()
        {
            if (destroyedVersion != null)
            {
                var debris = Instantiate(destroyedVersion, transform.position, transform.rotation);
                Destroy(debris, 10f);
            }

            if (destroyEffect != null)
            {
                var effect = Instantiate(destroyEffect, transform.position, Quaternion.identity);
                Destroy(effect, 3f);
            }

            if (destroySound != null)
                AudioSource.PlayClipAtPoint(destroySound, transform.position);

            Destroy(gameObject);
        }
    }
}
