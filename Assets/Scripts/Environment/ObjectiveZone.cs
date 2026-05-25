using UnityEngine;

namespace Claude.Environment
{
    [RequireComponent(typeof(Collider))]
    public class ObjectiveZone : MonoBehaviour
    {
        [SerializeField] private string objectiveId;
        [SerializeField] private ObjectiveType type = ObjectiveType.Reach;
        [SerializeField] private float holdTime = 5f;

        private float holdTimer;
        private bool playerInZone;
        private bool completed;

        public enum ObjectiveType
        {
            Reach,
            Hold,
            Interact
        }

        private void OnTriggerEnter(Collider other)
        {
            if (completed || !other.CompareTag("Player")) return;

            playerInZone = true;

            if (type == ObjectiveType.Reach)
                Complete();
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
                playerInZone = false;
        }

        private void Update()
        {
            if (completed || !playerInZone || type != ObjectiveType.Hold) return;

            holdTimer += Time.deltaTime;
            if (holdTimer >= holdTime)
                Complete();
        }

        private void Complete()
        {
            completed = true;
            GameManagement.MissionObjective.Instance?.CompleteObjective(objectiveId);
        }
    }
}
