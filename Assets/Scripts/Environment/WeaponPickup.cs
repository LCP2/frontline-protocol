using UnityEngine;

namespace Claude.Environment
{
    public class WeaponPickup : MonoBehaviour, Player.IInteractable
    {
        [SerializeField] private Weapons.WeaponData weaponData;
        [SerializeField] private GameObject weaponModel;
        [SerializeField] private float rotateSpeed = 50f;
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float bobHeight = 0.2f;

        private Vector3 startPosition;

        private void Start()
        {
            startPosition = transform.position;
        }

        private void Update()
        {
            // Floating and rotating animation
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
            Vector3 pos = startPosition;
            pos.y += Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = pos;
        }

        public string GetPrompt()
        {
            return $"Pick up {weaponData.weaponName}";
        }

        public void Interact(GameObject interactor)
        {
            var weaponManager = interactor.GetComponentInChildren<Weapons.WeaponManager>();
            if (weaponManager != null && weaponData.weaponPrefab != null)
            {
                var newWeapon = Instantiate(weaponData.weaponPrefab).GetComponent<Weapons.Weapon>();
                if (newWeapon != null)
                {
                    weaponManager.PickupWeapon(newWeapon);
                    Destroy(gameObject);
                }
            }
        }
    }
}
