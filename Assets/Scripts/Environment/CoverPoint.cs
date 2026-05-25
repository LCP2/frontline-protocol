using UnityEngine;

namespace Claude.Environment
{
    public class CoverPoint : MonoBehaviour
    {
        [SerializeField] private CoverType coverType = CoverType.Full;
        [SerializeField] private bool isOccupied;

        public CoverType Type => coverType;
        public bool IsOccupied { get => isOccupied; set => isOccupied = value; }
        public Vector3 Position => transform.position;

        public enum CoverType
        {
            Full,
            Half,
            Lean
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = isOccupied ? Color.red : Color.green;
            Gizmos.DrawWireCube(transform.position, new Vector3(0.5f, coverType == CoverType.Full ? 2f : 1f, 0.5f));
        }
    }
}
