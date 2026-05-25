using UnityEngine;

namespace Claude.Weapons
{
    [CreateAssetMenu(fileName = "NewWeapon", menuName = "Claude/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Info")]
        public string weaponName = "Rifle";
        public WeaponType weaponType = WeaponType.AssaultRifle;

        [Header("Stats")]
        public float damage = 25f;
        public float headShotMultiplier = 2.5f;
        public float fireRate = 0.1f;
        public float range = 100f;
        public float bulletSpread = 1.5f;

        [Header("Ammo")]
        public int magazineSize = 30;
        public int maxReserveAmmo = 180;
        public float reloadTime = 2.2f;

        [Header("Recoil")]
        public float recoilX = 0.5f;
        public float recoilY = 1.5f;
        public float recoilZ = 0.3f;
        public float recoilSnapBack = 5f;

        [Header("ADS")]
        public float adsSpeed = 8f;
        public float adsFovReduction = 20f;
        public float adsSpreadMultiplier = 0.3f;

        [Header("Movement")]
        public float moveSpeedMultiplier = 0.9f;
        public float adsMoveSpeedMultiplier = 0.6f;

        [Header("References")]
        public GameObject weaponPrefab;
        public AudioClip fireSound;
        public AudioClip reloadSound;
        public AudioClip emptySound;
        public AudioClip equipSound;

        [Header("Visual")]
        public Vector3 hipPosition;
        public Vector3 adsPosition;
        public ParticleSystem muzzleFlashPrefab;
    }

    public enum WeaponType
    {
        Pistol,
        SMG,
        AssaultRifle,
        Shotgun,
        SniperRifle,
        LMG,
        Launcher,
        Knife
    }
}
