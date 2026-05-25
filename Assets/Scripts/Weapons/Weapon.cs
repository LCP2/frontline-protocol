using UnityEngine;

namespace Claude.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private WeaponData data;
        [SerializeField] private Transform firePoint;
        [SerializeField] private Transform muzzleFlashPoint;

        private int currentAmmo;
        private int reserveAmmo;
        private float nextFireTime;
        private bool isReloading;
        private bool isAiming;
        private float reloadTimer;

        // Recoil state
        private Vector3 currentRecoil;
        private Vector3 recoilVelocity;

        public WeaponData Data => data;
        public int CurrentAmmo => currentAmmo;
        public int ReserveAmmo => reserveAmmo;
        public bool IsReloading => isReloading;
        public bool IsAiming => isAiming;
        public Vector3 CurrentRecoil => currentRecoil;

        private void OnEnable()
        {
            if (data == null) return;
            currentAmmo = data.magazineSize;
            reserveAmmo = data.maxReserveAmmo;
            isReloading = false;
        }

        private void Update()
        {
            HandleRecoilRecovery();

            if (isReloading)
            {
                reloadTimer -= Time.deltaTime;
                if (reloadTimer <= 0)
                    FinishReload();
            }
        }

        public bool TryFire(Transform cameraTransform)
        {
            if (isReloading || Time.time < nextFireTime || currentAmmo <= 0)
                return false;

            nextFireTime = Time.time + data.fireRate;
            currentAmmo--;

            // Raycast hit detection
            Vector3 spreadDir = GetSpreadDirection(cameraTransform);

            if (Physics.Raycast(cameraTransform.position, spreadDir, out RaycastHit hit, data.range))
            {
                ProcessHit(hit);
            }

            ApplyRecoil();
            SpawnMuzzleFlash();

            if (currentAmmo <= 0 && reserveAmmo > 0)
                StartReload();

            return true;
        }

        private Vector3 GetSpreadDirection(Transform cameraTransform)
        {
            float spread = data.bulletSpread * (isAiming ? data.adsSpreadMultiplier : 1f);
            Vector3 direction = cameraTransform.forward;

            direction += cameraTransform.right * Random.Range(-spread, spread) * 0.01f;
            direction += cameraTransform.up * Random.Range(-spread, spread) * 0.01f;

            return direction.normalized;
        }

        private void ProcessHit(RaycastHit hit)
        {
            float damage = data.damage;

            // Headshot check
            if (hit.collider.CompareTag("Head"))
                damage *= data.headShotMultiplier;

            // Apply damage to enemies
            var damageable = hit.collider.GetComponentInParent<IDamageable>();
            damageable?.TakeDamage(damage, hit.point, hit.normal);

            // Spawn impact effect
            SpawnImpactEffect(hit);
        }

        private void SpawnImpactEffect(RaycastHit hit)
        {
            // Impact effects will be handled by the ImpactManager
            ImpactManager.Instance?.SpawnImpact(hit.point, hit.normal, hit.collider.tag);
        }

        private void SpawnMuzzleFlash()
        {
            if (data.muzzleFlashPrefab != null && muzzleFlashPoint != null)
            {
                var flash = Instantiate(data.muzzleFlashPrefab, muzzleFlashPoint.position, muzzleFlashPoint.rotation);
                flash.transform.SetParent(muzzleFlashPoint);
                Destroy(flash.gameObject, 0.1f);
            }
        }

        private void ApplyRecoil()
        {
            currentRecoil += new Vector3(
                -data.recoilY,
                Random.Range(-data.recoilX, data.recoilX),
                Random.Range(-data.recoilZ, data.recoilZ)
            );
        }

        private void HandleRecoilRecovery()
        {
            currentRecoil = Vector3.SmoothDamp(currentRecoil, Vector3.zero, ref recoilVelocity, 1f / data.recoilSnapBack);
        }

        public void StartReload()
        {
            if (isReloading || reserveAmmo <= 0 || currentAmmo == data.magazineSize) return;

            isReloading = true;
            reloadTimer = data.reloadTime;

            if (data.reloadSound != null)
                AudioSource.PlayClipAtPoint(data.reloadSound, transform.position);
        }

        private void FinishReload()
        {
            int ammoNeeded = data.magazineSize - currentAmmo;
            int ammoToReload = Mathf.Min(ammoNeeded, reserveAmmo);

            currentAmmo += ammoToReload;
            reserveAmmo -= ammoToReload;
            isReloading = false;
        }

        public void SetAiming(bool aiming)
        {
            isAiming = aiming;
        }

        public void AddAmmo(int amount)
        {
            reserveAmmo = Mathf.Min(reserveAmmo + amount, data.maxReserveAmmo);
        }
    }

    public interface IDamageable
    {
        void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitNormal);
    }
}
