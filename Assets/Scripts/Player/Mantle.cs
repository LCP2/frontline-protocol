using UnityEngine;
using System.Collections;

namespace Claude.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class Mantle : MonoBehaviour
    {
        [SerializeField] private float mantleHeight = 1.5f;
        [SerializeField] private float mantleSpeed = 5f;
        [SerializeField] private float mantleCheckDistance = 1f;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private LayerMask mantleLayer = (1 << 0) | (1 << 9); // Default + Ground

        private CharacterController controller;
        private bool isMantling;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (isMantling) return;

            if (Input.GetButtonDown("Jump") && !controller.isGrounded)
                TryMantle();
        }

        private void TryMantle()
        {
            if (cameraTransform == null) return;

            Vector3 origin = transform.position + Vector3.up * 0.5f;
            Vector3 forward = new Vector3(cameraTransform.forward.x, 0, cameraTransform.forward.z).normalized;

            // Check for wall
            if (Physics.Raycast(origin, forward, out RaycastHit wallHit, mantleCheckDistance, mantleLayer))
            {
                // Check for ledge (raycast down from above)
                Vector3 topCheck = wallHit.point + Vector3.up * mantleHeight + forward * 0.3f;
                if (Physics.Raycast(topCheck, Vector3.down, out RaycastHit ledgeHit, mantleHeight, mantleLayer))
                {
                    float ledgeHeight = ledgeHit.point.y - transform.position.y;
                    if (ledgeHeight > 0.5f && ledgeHeight <= mantleHeight)
                    {
                        StartCoroutine(MantleRoutine(ledgeHit.point + Vector3.up * 0.1f));
                    }
                }
            }
        }

        private IEnumerator MantleRoutine(Vector3 targetPos)
        {
            isMantling = true;
            controller.enabled = false;

            Vector3 startPos = transform.position;
            float elapsed = 0;
            float duration = 1f / mantleSpeed;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                // Arc movement
                Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
                pos.y += Mathf.Sin(t * Mathf.PI) * 0.5f;
                transform.position = pos;
                yield return null;
            }

            transform.position = targetPos;
            controller.enabled = true;
            isMantling = false;
        }
    }
}
