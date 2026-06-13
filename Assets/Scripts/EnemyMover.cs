using UnityEngine;

namespace TowerDefenseStarter
{
    [RequireComponent(typeof(Collider2D))]
    public class EnemyMover : MonoBehaviour
    {
        public Transform target;

        [SerializeField] private float moveSpeed = 2.2f;
        [SerializeField] private float maxHealth = 12f;
        [SerializeField] private float towerDamage = 6f;
        [SerializeField] private int bounty = 2;
        [SerializeField] private float hitDistance = 0.8f;

        private float currentHealth;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        private void Update()
        {
            if (target == null)
            {
                return;
            }

            Vector2 toTarget = target.position - transform.position;
            float distance = toTarget.magnitude;

            if (distance <= hitDistance)
            {
                target.GetComponent<TowerHealth>()?.TakeDamage(towerDamage);
                Destroy(gameObject);
                return;
            }

            Vector2 direction = toTarget.normalized;
            transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
        }

        public void ScaleForWave(int waveIndex)
        {
            float scalar = 1f + waveIndex * 0.12f;
            maxHealth *= scalar;
            currentHealth = maxHealth;
            bounty += Mathf.FloorToInt(waveIndex * 0.5f);
        }

        public void TakeDamage(float amount)
        {
            currentHealth -= Mathf.Max(0f, amount);

            if (currentHealth <= 0f)
            {
                GameDirector.Instance?.AwardEnemyKill(bounty);
                Destroy(gameObject);
            }
        }
    }
}
