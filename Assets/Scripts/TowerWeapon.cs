using UnityEngine;

namespace TowerDefenseStarter
{
    public class TowerWeapon : MonoBehaviour
    {
        [SerializeField] private Projectile2D projectilePrefab;
        [SerializeField] private float range = 8f;
        [SerializeField] private float damage = 6f;
        [SerializeField] private float shotsPerSecond = 2f;

        private float nextShotTime;

        private void Update()
        {
            if (projectilePrefab == null || Time.time < nextShotTime)
            {
                return;
            }

            EnemyMover target = FindNearestEnemy();
            if (target == null)
            {
                return;
            }

            FireAt(target.transform.position);
            nextShotTime = Time.time + 1f / Mathf.Max(0.01f, shotsPerSecond);
        }

        private EnemyMover FindNearestEnemy()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
            EnemyMover nearest = null;
            float nearestSqrDistance = float.PositiveInfinity;

            foreach (Collider2D hit in hits)
            {
                EnemyMover enemy = hit.GetComponent<EnemyMover>();
                if (enemy == null)
                {
                    continue;
                }

                float sqrDistance = (enemy.transform.position - transform.position).sqrMagnitude;
                if (sqrDistance < nearestSqrDistance)
                {
                    nearestSqrDistance = sqrDistance;
                    nearest = enemy;
                }
            }

            return nearest;
        }

        private void FireAt(Vector3 worldPosition)
        {
            Vector2 direction = worldPosition - transform.position;
            Projectile2D projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.Launch(direction, damage);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
