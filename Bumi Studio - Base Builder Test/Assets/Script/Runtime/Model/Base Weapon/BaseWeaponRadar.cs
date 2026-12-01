using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class BaseWeaponRadar : MonoBehaviour
    {
        [Header("Radar Component")]
        [SerializeField] private BaseWeaponActive _baseWeaponActive;
        [SerializeField] private LayerMask _enemyLayer;
        [SerializeField] private Transform _target;
        [Tooltip("Set to 0 to use the weapon AttackRange.")]
        private float _castRadius;
        [SerializeField] private bool _showRay = true;

        private void Update()
        {
            DetectTarget();
        }

        private void DetectTarget()
        {
            if (_baseWeaponActive == null)
            {
                ClearTarget();
                return;
            }

            float radius = GetRadius();
            RaycastHit2D hit = Physics2D.CircleCast(transform.position,radius,Vector2.right,0f,
                            _enemyLayer);

            Transform closestTarget = null;
            if (hit.collider != null)
            {
                IDamagable damagable = hit.collider.GetComponentInParent<IDamagable>();
                if (damagable is Component damagableComponent)
                {
                    closestTarget = damagableComponent.transform;
                }
            }

            if (_showRay)
                DrawDebugCircle(transform.position, radius, closestTarget != null ? Color.green : Color.red);

            if (closestTarget == null)
            {
                ClearTarget();
                return;
            }

            SetTarget(closestTarget);
        }

        private float GetRadius()
        {
            if (_castRadius > 0f)
                return _castRadius;

            return Mathf.Max(0f, _baseWeaponActive.AttackRange);
        }

        private void SetTarget(Transform target)
        {
            _target = target;
            _baseWeaponActive.EnemyTarget = target;
        }

        private void ClearTarget()
        {
            _target = null;

            if (_baseWeaponActive != null)
                _baseWeaponActive.EnemyTarget = null;
        }

        private static void DrawDebugCircle(Vector2 center, float radius, Color color)
        {
            const int segments = 32;
            float angleStep = 360f / segments;
            Vector2 previousPoint = center + Vector2.up * radius;

            for (int i = 1; i <= segments; i++)
            {
                float angle = angleStep * i * Mathf.Deg2Rad;
                Vector2 nextPoint = center + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
                Debug.DrawLine(previousPoint, nextPoint, color);
                previousPoint = nextPoint;
            }
        }
    }
}
