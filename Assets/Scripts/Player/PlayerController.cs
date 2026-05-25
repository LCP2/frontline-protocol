using UnityEngine;

namespace Claude.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float sprintSpeed = 9f;
        [SerializeField] private float crouchSpeed = 2.5f;
        [SerializeField] private float jumpForce = 7f;
        [SerializeField] private float gravity = 20f;

        [Header("Look")]
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float maxLookAngle = 80f;
        [SerializeField] private Transform cameraHolder;

        [Header("Crouch")]
        [SerializeField] private float standHeight = 2f;
        [SerializeField] private float crouchHeight = 1.2f;
        [SerializeField] private float crouchTransitionSpeed = 8f;

        [Header("Head Bob")]
        [SerializeField] private float bobFrequency = 8f;
        [SerializeField] private float bobAmplitude = 0.05f;

        [Header("Stamina")]
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaDrain = 20f;
        [SerializeField] private float staminaRegen = 15f;

        private CharacterController controller;
        private Vector3 velocity;
        private float xRotation;
        private bool isSprinting;
        private bool isCrouching;
        private float currentStamina;
        private float bobTimer;
        private float defaultCamY;
        private PlayerHealth playerHealth;

        public bool IsSprinting => isSprinting;
        public bool IsCrouching => isCrouching;
        public bool IsGrounded => controller.isGrounded;
        public float CurrentStamina => currentStamina;
        public float MaxStamina => maxStamina;
        public Vector3 Velocity => velocity;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
            playerHealth = GetComponent<PlayerHealth>();
            currentStamina = maxStamina;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (cameraHolder != null)
                defaultCamY = cameraHolder.localPosition.y;
        }

        private void Update()
        {
            if (playerHealth != null && playerHealth.IsDead) return;

            HandleLook();
            HandleMovement();
            HandleCrouch();
            HandleHeadBob();
        }

        private void HandleLook()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

            if (cameraHolder != null)
                cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

            transform.Rotate(Vector3.up * mouseX);
        }

        private void HandleMovement()
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");

            isSprinting = Input.GetKey(KeyCode.LeftShift) && moveZ > 0 && !isCrouching && currentStamina > 0;

            float speed = isCrouching ? crouchSpeed : (isSprinting ? sprintSpeed : walkSpeed);

            Vector3 move = transform.right * moveX + transform.forward * moveZ;
            controller.Move(move * speed * Time.deltaTime);

            if (controller.isGrounded && velocity.y < 0)
                velocity.y = -2f;

            if (Input.GetButtonDown("Jump") && controller.isGrounded && !isCrouching)
                velocity.y = jumpForce;

            velocity.y -= gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);

            // Stamina
            if (isSprinting)
                currentStamina = Mathf.Max(0, currentStamina - staminaDrain * Time.deltaTime);
            else
                currentStamina = Mathf.Min(maxStamina, currentStamina + staminaRegen * Time.deltaTime);
        }

        private void HandleCrouch()
        {
            if (Input.GetKeyDown(KeyCode.C))
                isCrouching = !isCrouching;

            float targetHeight = isCrouching ? crouchHeight : standHeight;
            controller.height = Mathf.Lerp(controller.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
        }

        private void HandleHeadBob()
        {
            if (cameraHolder == null) return;

            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
            {
                float bobMultiplier = isSprinting ? 1.5f : 1f;
                bobTimer += Time.deltaTime * bobFrequency * bobMultiplier;
                float bobOffset = Mathf.Sin(bobTimer) * bobAmplitude * bobMultiplier;

                Vector3 camPos = cameraHolder.localPosition;
                camPos.y = defaultCamY + bobOffset;
                cameraHolder.localPosition = camPos;
            }
            else
            {
                bobTimer = 0;
                Vector3 camPos = cameraHolder.localPosition;
                camPos.y = Mathf.Lerp(camPos.y, defaultCamY, crouchTransitionSpeed * Time.deltaTime);
                cameraHolder.localPosition = camPos;
            }
        }

        public void SetSensitivity(float sens)
        {
            mouseSensitivity = sens;
        }
    }
}
