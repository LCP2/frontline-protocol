using UnityEngine;
using System;
using System.Collections.Generic;

namespace Claude.GameManagement
{
    public class MissionObjective : MonoBehaviour
    {
        public static MissionObjective Instance { get; private set; }

        [SerializeField] private List<Objective> objectives = new List<Objective>();

        public IReadOnlyList<Objective> Objectives => objectives;
        public event Action<Objective> OnObjectiveCompleted;
        public event Action OnAllObjectivesCompleted;

        private void Awake()
        {
            Instance = this;
        }

        public void CompleteObjective(string objectiveId)
        {
            var obj = objectives.Find(o => o.id == objectiveId);
            if (obj != null && !obj.isCompleted)
            {
                obj.isCompleted = true;
                OnObjectiveCompleted?.Invoke(obj);

                if (objectives.TrueForAll(o => o.isCompleted || o.isOptional))
                {
                    OnAllObjectivesCompleted?.Invoke();
                    GameManager.Instance?.CompleteMission();
                }
            }
        }

        public Objective GetCurrentObjective()
        {
            return objectives.Find(o => !o.isCompleted && !o.isOptional);
        }
    }

    [System.Serializable]
    public class Objective
    {
        public string id;
        public string description;
        public bool isOptional;
        public bool isCompleted;
        public Transform waypointTarget;
    }
}
