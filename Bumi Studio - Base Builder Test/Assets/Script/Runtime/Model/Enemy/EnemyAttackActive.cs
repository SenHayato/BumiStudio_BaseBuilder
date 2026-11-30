using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class EnemyAttackActive : MonoBehaviour
    {
        [Header("Enemy Script")]
        [SerializeField] private EnemyActive _enemyActive;
        [SerializeField] private EnemySightActive _enemySightActive;
        private LayerMask _playerBase => _enemySightActive.PlayerBase;
        private Transform _attacktarget;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if ((_playerBase.value & (1 << other.gameObject.layer)) == 0)
                return;

            _attacktarget = other.transform;
            IDamagable idamageable = other.GetComponent<IDamagable>();
            if (idamageable != null)
            {
                idamageable.TakeDamage(_enemyActive.AttackDamage);
            }

            Debug.Log($"{other.name} Masuk Serangan");
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.transform != _attacktarget)
                return;

            _attacktarget = null;

            _enemyActive.StateMachine.ChangeState(_enemyActive.EnemyMoveState);
        }

        private void CheckTarget()
        {
            if (_attacktarget == null)
            {
                _enemyActive.StateMachine.ChangeState(_enemyActive.EnemyMoveState);
            }
        }

        private void Update()
        {
            CheckTarget();
        }
    }
}
