using UnityEngine;

namespace Claude.Environment
{
    public class DoorController : MonoBehaviour, Player.IInteractable
    {
        [SerializeField] private bool isLocked;
        [SerializeField] private string requiredKeyId;
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float openSpeed = 3f;
        [SerializeField] private AudioClip openSound;
        [SerializeField] private AudioClip lockedSound;
        [SerializeField] private bool breachable;

        private bool isOpen;
        private Quaternion closedRotation;
        private Quaternion openRotation;

        private void Start()
        {
            closedRotation = transform.rotation;
            openRotation = Quaternion.Euler(transform.eulerAngles + Vector3.up * openAngle);
        }

        private void Update()
        {
            Quaternion target = isOpen ? openRotation : closedRotation;
            transform.rotation = Quaternion.Slerp(transform.rotation, target, openSpeed * Time.deltaTime);
        }

        public string GetPrompt()
        {
            if (isLocked) return "Locked";
            return isOpen ? "Close Door" : "Open Door";
        }

        public void Interact(GameObject interactor)
        {
            if (isLocked)
            {
                if (lockedSound != null)
                    AudioSource.PlayClipAtPoint(lockedSound, transform.position);
                return;
            }

            isOpen = !isOpen;

            if (openSound != null)
                AudioSource.PlayClipAtPoint(openSound, transform.position);
        }

        public void Unlock()
        {
            isLocked = false;
        }

        public void Breach()
        {
            if (!breachable) return;
            isLocked = false;
            isOpen = true;
        }
    }
}
