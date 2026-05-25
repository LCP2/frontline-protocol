using UnityEngine;

namespace Claude.Player
{
    public class CameraRecoil : MonoBehaviour
    {
        [SerializeField] private Transform cameraHolder;

        private Weapons.WeaponManager weaponManager;
        private Vector3 currentRotation;

        private void Start()
        {
            weaponManager = GetComponentInChildren<Weapons.WeaponManager>();
        }

        private void Update()
        {
            if (weaponManager?.CurrentWeapon == null || cameraHolder == null) return;

            Vector3 recoil = weaponManager.CurrentWeapon.CurrentRecoil;
            currentRotation = Vector3.Lerp(currentRotation, recoil, 10f * Time.deltaTime);

            cameraHolder.localRotation *= Quaternion.Euler(currentRotation);
        }
    }
}
