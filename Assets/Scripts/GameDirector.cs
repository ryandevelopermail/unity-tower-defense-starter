using UnityEngine;

namespace TowerDefenseStarter
{
    public class GameDirector : MonoBehaviour
    {
        public static GameDirector Instance { get; private set; }

        [SerializeField] private int startingCurrency = 0;

        public int Currency { get; private set; }
        public int EnemiesDestroyed { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Currency = startingCurrency;
        }

        public void AwardEnemyKill(int bounty)
        {
            EnemiesDestroyed++;
            Currency += Mathf.Max(0, bounty);
            Debug.Log($"Enemy destroyed. Currency: {Currency}, kills: {EnemiesDestroyed}");
        }
    }
}
