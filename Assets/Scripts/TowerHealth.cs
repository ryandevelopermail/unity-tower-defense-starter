using UnityEngine;

namespace TowerDefenseStarter
{
    public class TowerHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            CurrentHealth = Mathf.Max(0f, CurrentHealth - Mathf.Max(0f, amount));
            Debug.Log($"Tower took {amount:0.0} damage. HP: {CurrentHealth:0.0}/{maxHealth:0.0}");

            if (CurrentHealth <= 0f)
            {
                Debug.Log("Tower destroyed. Game over hook goes here.");
            }
        }
    }
}
