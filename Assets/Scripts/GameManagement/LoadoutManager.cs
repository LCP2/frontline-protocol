using UnityEngine;
using System.Collections.Generic;

namespace Claude.GameManagement
{
    public class LoadoutManager : MonoBehaviour
    {
        public static LoadoutManager Instance { get; private set; }

        [System.Serializable]
        public class Loadout
        {
            public string loadoutName = "Custom Class";
            public Weapons.WeaponData primaryWeapon;
            public Weapons.WeaponData secondaryWeapon;
            public string perk1;
            public string perk2;
            public string perk3;
            public string lethalEquipment;
            public string tacticalEquipment;
        }

        [SerializeField] private List<Loadout> availableLoadouts = new List<Loadout>();
        [SerializeField] private int selectedLoadout;

        public Loadout CurrentLoadout => selectedLoadout < availableLoadouts.Count
            ? availableLoadouts[selectedLoadout] : null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SelectLoadout(int index)
        {
            if (index >= 0 && index < availableLoadouts.Count)
                selectedLoadout = index;
        }

        public List<Loadout> GetAllLoadouts()
        {
            return availableLoadouts;
        }
    }
}
