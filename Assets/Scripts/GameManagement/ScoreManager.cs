using UnityEngine;
using System;

namespace Claude.GameManagement
{
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        private int kills;
        private int headshots;
        private int deaths;
        private int score;
        private int killStreak;
        private int bestKillStreak;

        [Header("Score Values")]
        [SerializeField] private int killScore = 100;
        [SerializeField] private int headshotBonus = 50;
        [SerializeField] private int streakBonusPerKill = 25;

        public int Kills => kills;
        public int Headshots => headshots;
        public int Deaths => deaths;
        public int Score => score;
        public int KillStreak => killStreak;
        public int BestKillStreak => bestKillStreak;
        public float KDRatio => deaths > 0 ? (float)kills / deaths : kills;

        public event Action<int> OnScoreChanged;
        public event Action<int> OnKillStreakChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void AddKill(bool isHeadshot = false)
        {
            kills++;
            killStreak++;
            bestKillStreak = Mathf.Max(bestKillStreak, killStreak);

            int points = killScore + (killStreak - 1) * streakBonusPerKill;
            if (isHeadshot)
            {
                headshots++;
                points += headshotBonus;
            }

            score += points;
            OnScoreChanged?.Invoke(score);
            OnKillStreakChanged?.Invoke(killStreak);

            CheckStreakRewards();
        }

        public void AddDeath()
        {
            deaths++;
            killStreak = 0;
            OnKillStreakChanged?.Invoke(killStreak);
        }

        private void CheckStreakRewards()
        {
            switch (killStreak)
            {
                case 3:
                    Debug.Log("UAV Available! (3 Kill Streak)");
                    break;
                case 5:
                    Debug.Log("Airstrike Available! (5 Kill Streak)");
                    break;
                case 7:
                    Debug.Log("Attack Helicopter Available! (7 Kill Streak)");
                    break;
                case 10:
                    Debug.Log("Chopper Gunner Available! (10 Kill Streak)");
                    break;
                case 15:
                    Debug.Log("Tactical Nuke Available! (15 Kill Streak)");
                    break;
            }
        }

        public void ResetStats()
        {
            kills = headshots = deaths = score = killStreak = bestKillStreak = 0;
        }
    }
}
