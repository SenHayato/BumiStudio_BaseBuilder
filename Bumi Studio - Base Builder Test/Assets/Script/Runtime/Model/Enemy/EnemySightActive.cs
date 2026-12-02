using System.Collections;
using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class EnemySightActive : MonoBehaviour
    {
        [Header("Enemy Detection")]
        [SerializeField] private EnemyActive _enemyActive;
        [SerializeField] private LayerMask _playerBase;
        [SerializeField] private Transform _baseTarget;
        // [SerializeField] private Transform _detectionObj;
        [SerializeField] private SpriteRenderer _detectionRenderer;
        [SerializeField] private Vector2 _castSize;
        [SerializeField] private bool _showRay = true;

        private void Start()
        {
            _detectionRenderer.enabled = false;
            _castSize = new(_enemyActive.AttackRange, 2f);
            // _detectionObj.localScale = new(_enemyActive.AttackRange, 2f);
            // _detectionRenderer.transform.localScale = _castSize;
        }

        private Coroutine _damageLoop;
        private void LookingTarget()
        {
            Vector2 direction = _enemyActive.IsLeft ? Vector2.left : Vector2.right;
            Vector2 castCenter = (Vector2)transform.position + direction * (_castSize.x * 0.5f);
            RaycastHit2D hit = Physics2D.BoxCast(castCenter, _castSize, 0f, direction,
                0f, _playerBase);

            if (_showRay)
            {
                Color rayColor = hit.collider != null ? Color.green : Color.red;
                DrawCastDebug(castCenter, direction, rayColor);
            }

            if (hit.collider != null)
            {
                SetTarget(hit.collider);
                return;
            }

            ClearTarget();
        }

        private void DrawCastDebug(Vector2 castCenter, Vector2 direction, Color color)
        {
            Vector2 alongDirection = direction * (_castSize.x * 0.5f);
            Vector2 perpendicular = new Vector2(-direction.y, direction.x) * (_castSize.y * 0.5f);

            DrawDebugBox(castCenter, alongDirection, perpendicular, color);
        }

        private static void DrawDebugBox(Vector2 center, Vector2 alongDirection,
            Vector2 perpendicular, Color color)
        {
            Vector2 front = center + alongDirection;
            Vector2 back = center - alongDirection;
            Vector2 topFront = front + perpendicular;
            Vector2 bottomFront = front - perpendicular;
            Vector2 topBack = back + perpendicular;
            Vector2 bottomBack = back - perpendicular;

            Debug.DrawLine(topFront, bottomFront, color);
            Debug.DrawLine(topBack, bottomBack, color);
            Debug.DrawLine(topFront, topBack, color);
            Debug.DrawLine(bottomFront, bottomBack, color);
        }

        private void Update()
        {
            LookingTarget();
        }

        private void SetTarget(Collider2D targetCollider)
        {
            if (_baseTarget == targetCollider.transform)
                return;

            ClearTarget();
            _baseTarget = targetCollider.transform;
            _detectionRenderer.enabled = true;

            IDamagable damagable = targetCollider.GetComponentInParent<IDamagable>();
            if (damagable != null)
            {
                _damageLoop = StartCoroutine(GiveDamage(damagable));
            }

            _enemyActive.StateMachine.ChangeState(_enemyActive.EnemyAttackState);
        }

        private void ClearTarget()
        {
            bool hadTarget = _baseTarget != null || _damageLoop != null;

            if (!hadTarget)
            {
                _detectionRenderer.enabled = false;
                return;
            }

            _baseTarget = null;
            _detectionRenderer.enabled = false;
            if (_damageLoop != null)
            {
                StopCoroutine(_damageLoop);
                _damageLoop = null;
            }
            _enemyActive.StateMachine.ChangeState(_enemyActive.EnemyMoveState);
        }

        private IEnumerator GiveDamage(IDamagable idamageable)
        {
            while (true)
            {
                if (idamageable == null ||
                    (idamageable is UnityEngine.Object unityObject && unityObject == null))
                {
                    yield break;
                }

                idamageable.TakeDamage(_enemyActive.AttackDamage);
                AudioService.Instance.PlaySound(SoundType.Attack);
                _detectionRenderer.enabled = true;
                yield return new WaitForSeconds(_enemyActive.AttackSpeed);
                _detectionRenderer.enabled = false;
            }
        }
    }
}
