using UnityEngine;
using UnityEngine.UI;

namespace Claude.UI
{
    public class HUDManager : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private Image healthBar;
        [SerializeField] private Image damageOverlay;
        [SerializeField] private float damageFlashSpeed = 3f;

        [Header("Ammo")]
        [SerializeField] private Text ammoText;
        [SerializeField] private Text reserveAmmoText;
        [SerializeField] private Text weaponNameText;
        [SerializeField] private Text grenadeCountText;

        [Header("Crosshair")]
        [SerializeField] private GameObject crosshair;
        [SerializeField] private Image[] crosshairParts;
        [SerializeField] private float crosshairSpreadSpeed = 5f;

        [Header("Score")]
        [SerializeField] private Text scoreText;
        [SerializeField] private Text killStreakText;

        [Header("Objective")]
        [SerializeField] private Text objectiveText;
        [SerializeField] private Image objectiveMarker;

        [Header("Interaction")]
        [SerializeField] private Text interactPrompt;

        [Header("Stamina")]
        [SerializeField] private Image staminaBar;

        [Header("Hitmarker")]
        [SerializeField] private GameObject hitmarker;
        [SerializeField] private float hitmarkerDuration = 0.15f;

        [Header("Kill Feed")]
        [SerializeField] private Transform killFeedParent;
        [SerializeField] private GameObject killFeedEntryPrefab;

        private Player.PlayerHealth playerHealth;
        private Player.PlayerController playerController;
        private Weapons.WeaponManager weaponManager;
        private float damageAlpha;
        private float hitmarkerTimer;

        private void Start()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<Player.PlayerHealth>();
                playerController = player.GetComponent<Player.PlayerController>();
                weaponManager = player.GetComponentInChildren<Weapons.WeaponManager>();

                if (playerHealth != null)
                {
                    playerHealth.OnHealthChanged += UpdateHealthBar;
                    playerHealth.OnDamageTaken += ShowDamageOverlay;
                }
            }

            if (GameManagement.ScoreManager.Instance != null)
            {
                GameManagement.ScoreManager.Instance.OnScoreChanged += UpdateScore;
                GameManagement.ScoreManager.Instance.OnKillStreakChanged += UpdateKillStreak;
            }
        }

        private void Update()
        {
            UpdateAmmoDisplay();
            UpdateCrosshair();
            UpdateStamina();
            UpdateDamageOverlay();
            UpdateHitmarker();
            UpdateObjective();
            UpdateInteractionPrompt();
        }

        private void UpdateHealthBar(float percent)
        {
            if (healthBar != null)
                healthBar.fillAmount = percent;
        }

        private void ShowDamageOverlay(Vector3 direction)
        {
            damageAlpha = 0.6f;
        }

        private void UpdateDamageOverlay()
        {
            if (damageOverlay == null) return;

            damageAlpha = Mathf.Max(0, damageAlpha - damageFlashSpeed * Time.deltaTime);
            Color c = damageOverlay.color;
            c.a = damageAlpha;
            damageOverlay.color = c;
        }

        private void UpdateAmmoDisplay()
        {
            if (weaponManager == null || weaponManager.CurrentWeapon == null) return;

            var weapon = weaponManager.CurrentWeapon;

            if (ammoText != null)
                ammoText.text = weapon.CurrentAmmo.ToString();

            if (reserveAmmoText != null)
                reserveAmmoText.text = weapon.ReserveAmmo.ToString();

            if (weaponNameText != null)
                weaponNameText.text = weapon.Data.weaponName;
        }

        private void UpdateCrosshair()
        {
            if (crosshair == null) return;

            bool shouldShow = weaponManager != null && !weaponManager.IsAiming;
            crosshair.SetActive(shouldShow);
        }

        private void UpdateStamina()
        {
            if (staminaBar == null || playerController == null) return;
            staminaBar.fillAmount = playerController.CurrentStamina / playerController.MaxStamina;
        }

        private void UpdateScore(int score)
        {
            if (scoreText != null)
                scoreText.text = score.ToString();
        }

        private void UpdateKillStreak(int streak)
        {
            if (killStreakText == null) return;

            if (streak >= 3)
            {
                killStreakText.gameObject.SetActive(true);
                killStreakText.text = $"{streak}x STREAK";
            }
            else
            {
                killStreakText.gameObject.SetActive(false);
            }
        }

        private void UpdateObjective()
        {
            if (objectiveText == null) return;

            var mission = GameManagement.MissionObjective.Instance;
            if (mission != null)
            {
                var current = mission.GetCurrentObjective();
                objectiveText.text = current != null ? current.description : "All objectives complete";
            }
        }

        private void UpdateInteractionPrompt()
        {
            if (interactPrompt == null) return;

            var interaction = playerController?.GetComponent<Player.PlayerInteraction>();
            if (interaction != null && interaction.CanInteract)
            {
                interactPrompt.gameObject.SetActive(true);
                interactPrompt.text = $"[F] {interaction.InteractionPrompt}";
            }
            else
            {
                interactPrompt.gameObject.SetActive(false);
            }
        }

        public void ShowHitmarker()
        {
            hitmarkerTimer = hitmarkerDuration;
            if (hitmarker != null) hitmarker.SetActive(true);
        }

        private void UpdateHitmarker()
        {
            if (hitmarker == null) return;

            if (hitmarkerTimer > 0)
            {
                hitmarkerTimer -= Time.deltaTime;
                if (hitmarkerTimer <= 0)
                    hitmarker.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged -= UpdateHealthBar;
                playerHealth.OnDamageTaken -= ShowDamageOverlay;
            }

            if (GameManagement.ScoreManager.Instance != null)
            {
                GameManagement.ScoreManager.Instance.OnScoreChanged -= UpdateScore;
                GameManagement.ScoreManager.Instance.OnKillStreakChanged -= UpdateKillStreak;
            }
        }
    }
}
