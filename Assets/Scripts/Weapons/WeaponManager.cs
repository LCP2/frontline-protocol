using UnityEngine;

namespace Claude.Weapons
{
    public class WeaponManager : MonoBehaviour
    {
        [SerializeField] private Transform weaponHolder;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Weapon[] loadout = new Weapon[2];
        [SerializeField] private int startingWeaponIndex = 0;

        [Header("Weapon Sway")]
        [SerializeField] private float swayAmount = 0.02f;
        [SerializeField] private float swaySmooth = 6f;
        [SerializeField] private float maxSway = 0.06f;

        private int currentWeaponIndex;
        private Weapon currentWeapon;
        private bool isSwitching;
        private float switchTimer;
        private const float SwitchDuration = 0.5f;

        // ADS
        private bool isAiming;
        private float adsLerp;

        public Weapon CurrentWeapon => currentWeapon;
        public bool IsAiming => isAiming;

        private void Start()
        {
            EquipWeapon(startingWeaponIndex);
        }

        private void Update()
        {
            if (currentWeapon == null) return;

            HandleInput();
            HandleWeaponSway();
            HandleADS();
            HandleSwitching();
        }

        private void HandleInput()
        {
            if (isSwitching) return;

            // Fire
            if (currentWeapon.Data.weaponType == WeaponType.Pistol ||
                currentWeapon.Data.weaponType == WeaponType.SniperRifle ||
                currentWeapon.Data.weaponType == WeaponType.Shotgun)
            {
                if (Input.GetMouseButtonDown(0))
                    Fire();
            }
            else
            {
                if (Input.GetMouseButton(0))
                    Fire();
            }

            // ADS
            isAiming = Input.GetMouseButton(1);
            currentWeapon.SetAiming(isAiming);

            // Reload
            if (Input.GetKeyDown(KeyCode.R))
                currentWeapon.StartReload();

            // Weapon switching
            if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchWeapon(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchWeapon(1);

            // Scroll switch
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0)
            {
                int next = currentWeaponIndex + (scroll > 0 ? -1 : 1);
                next = Mathf.Clamp(next, 0, loadout.Length - 1);
                if (next != currentWeaponIndex)
                    SwitchWeapon(next);
            }
        }

        private void Fire()
        {
            if (currentWeapon.TryFire(cameraTransform))
            {
                if (currentWeapon.Data.fireSound != null)
                    AudioSource.PlayClipAtPoint(currentWeapon.Data.fireSound, transform.position);
            }
        }

        private void HandleWeaponSway()
        {
            if (weaponHolder == null) return;

            float mouseX = Input.GetAxis("Mouse X") * swayAmount;
            float mouseY = Input.GetAxis("Mouse Y") * swayAmount;

            mouseX = Mathf.Clamp(mouseX, -maxSway, maxSway);
            mouseY = Mathf.Clamp(mouseY, -maxSway, maxSway);

            Vector3 targetPos = new Vector3(-mouseX, -mouseY, 0);
            weaponHolder.localPosition = Vector3.Lerp(weaponHolder.localPosition, targetPos, swaySmooth * Time.deltaTime);
        }

        private void HandleADS()
        {
            if (currentWeapon == null || currentWeapon.Data == null) return;

            float targetLerp = isAiming ? 1f : 0f;
            adsLerp = Mathf.Lerp(adsLerp, targetLerp, currentWeapon.Data.adsSpeed * Time.deltaTime);

            Vector3 targetPosition = Vector3.Lerp(
                currentWeapon.Data.hipPosition,
                currentWeapon.Data.adsPosition,
                adsLerp
            );

            currentWeapon.transform.localPosition = targetPosition;
        }

        private void SwitchWeapon(int index)
        {
            if (index == currentWeaponIndex || index >= loadout.Length || loadout[index] == null) return;

            isSwitching = true;
            switchTimer = SwitchDuration;
            currentWeaponIndex = index;
        }

        private void HandleSwitching()
        {
            if (!isSwitching) return;

            switchTimer -= Time.deltaTime;
            if (switchTimer <= 0)
            {
                EquipWeapon(currentWeaponIndex);
                isSwitching = false;
            }
        }

        private void EquipWeapon(int index)
        {
            for (int i = 0; i < loadout.Length; i++)
            {
                if (loadout[i] != null)
                    loadout[i].gameObject.SetActive(i == index);
            }

            currentWeaponIndex = index;
            currentWeapon = loadout[index];
        }

        public void PickupWeapon(Weapon newWeapon)
        {
            if (loadout[currentWeaponIndex] != null)
                Destroy(loadout[currentWeaponIndex].gameObject);

            loadout[currentWeaponIndex] = newWeapon;
            newWeapon.transform.SetParent(weaponHolder);
            newWeapon.transform.localPosition = Vector3.zero;
            newWeapon.transform.localRotation = Quaternion.identity;
            currentWeapon = newWeapon;
        }
    }
}
