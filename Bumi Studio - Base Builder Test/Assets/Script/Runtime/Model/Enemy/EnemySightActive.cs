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
        [SerializeField] private SpriteRenderer _detectionRenderer;
        [SerializeField] private bool _showRay;

        private void Start()
        {
            _detectionRenderer.enabled = false;
        }

        private Coroutine _damageLoop;
        private void LookingTarget()
        {
            Vector2 direction = _enemyActive.IsLeft ? Vector2.left : Vector2.right;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction,
                _enemyActive.AttackRange, _playerBase);

            if (_showRay)
            {
                Color rayColor = hit.collider != null ? Color.green : Color.red;
                Debug.DrawRay(transform.position, direction * _enemyActive.AttackRange, rayColor);
            }

            if (hit.collider != null)
            {
                SetTarget(hit.collider);
                return;
            }

            ClearTarget();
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
            if (_baseTarget == null)
                return;

            _baseTarget = null;
            _detectionRenderer.enabled = false;
            _enemyActive.StateMachine.ChangeState(_enemyActive.EnemyMoveState);

            if (_damageLoop != null)
            {
                StopCoroutine(_damageLoop);
                _damageLoop = null;
            }
        }

        private IEnumerator GiveDamage(IDamagable idamageable)
        {
            while (true)
            {
                idamageable.TakeDamage(_enemyActive.AttackDamage);
                yield return new WaitForSeconds(_enemyActive.AttackSpeed);
            }
        }
    }
}
