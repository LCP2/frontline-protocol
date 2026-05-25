using UnityEngine;

namespace Claude.Player
{
    public class Leaning : MonoBehaviour
    {
        [SerializeField] private Transform cameraHolder;
        [SerializeField] private float leanAngle = 15f;
        [SerializeField] private float leanOffset = 0.5f;
        [SerializeField] private float leanSpeed = 8f;

        private float currentLean;
        private float targetLean;

        private void Update()
        {
            targetLean = 0;

            if (Input.GetKey(KeyCode.Q)) targetLean = 1f;
            else if (Input.GetKey(KeyCode.E)) targetLean = -1f;

            currentLean = Mathf.Lerp(currentLean, targetLean, leanSpeed * Time.deltaTime);

            if (cameraHolder != null)
            {
                cameraHolder.localRotation *= Quaternion.Euler(0, 0, currentLean * leanAngle);
                Vector3 pos = cameraHolder.localPosition;
                pos.x = currentLean * leanOffset;
                cameraHolder.localPosition = pos;
            }
        }
    }
}
