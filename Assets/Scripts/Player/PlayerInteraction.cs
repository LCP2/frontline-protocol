using UnityEngine;

namespace Claude.Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private float interactRange = 3f;
        [SerializeField] private LayerMask interactLayer = 1 << 8; // Interactable
        [SerializeField] private Transform cameraTransform;

        private IInteractable currentInteractable;

        public string InteractionPrompt { get; private set; }
        public bool CanInteract => currentInteractable != null;

        private void Update()
        {
            CheckForInteractable();

            if (currentInteractable != null && Input.GetKeyDown(KeyCode.F))
            {
                currentInteractable.Interact(gameObject);
            }
        }

        private void CheckForInteractable()
        {
            if (cameraTransform == null) return;

            if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, interactRange, interactLayer))
            {
                var interactable = hit.collider.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    currentInteractable = interactable;
                    InteractionPrompt = interactable.GetPrompt();
                    return;
                }
            }

            currentInteractable = null;
            InteractionPrompt = "";
        }
    }

    public interface IInteractable
    {
        void Interact(GameObject interactor);
        string GetPrompt();
    }
}
