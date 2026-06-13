using UnityEngine;

namespace TowerDefenseStarter
{
    [RequireComponent(typeof(Collider2D))]
    public class Projectile2D : MonoBehaviour
    {
        [SerializeField] private float speed = 12f;
        [SerializeField] private float damage = 6f;
        [SerializeField] private float lifetime = 2.5f;

        private Vector2 velocity;

        private void Start()
        {
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.position += (Vector3)(velocity * Time.deltaTime);
        }

        public void Launch(Vector2 direction, float damageOverride)
        {
            velocity = direction.normalized * speed;
            damage = damageOverride;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            EnemyMover enemy = other.GetComponent<EnemyMover>();
            if (enemy == null)
            {
                return;
            }

            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
