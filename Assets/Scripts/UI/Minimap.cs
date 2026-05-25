using UnityEngine;

namespace Claude.UI
{
    public class Minimap : MonoBehaviour
    {
        [SerializeField] private Camera minimapCamera;
        [SerializeField] private Transform player;
        [SerializeField] private float height = 40f;
        [SerializeField] private float zoomLevel = 30f;
        [SerializeField] private bool rotateWithPlayer = true;

        private void LateUpdate()
        {
            if (player == null || minimapCamera == null) return;

            Vector3 newPos = player.position;
            newPos.y = player.position.y + height;
            minimapCamera.transform.position = newPos;

            if (rotateWithPlayer)
                minimapCamera.transform.rotation = Quaternion.Euler(90f, player.eulerAngles.y, 0f);
            else
                minimapCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            minimapCamera.orthographicSize = zoomLevel;
        }
    }
}
