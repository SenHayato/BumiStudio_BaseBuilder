using UnityEngine;

namespace SenHayato.Runtime
{
    public class EnemySightActive : MonoBehaviour
    {
        [Header("Enemy Detection")]
        [SerializeField] private EnemyActive _enemyActive;
        [SerializeField] private LayerMask _playerBase;
        [SerializeField] private Transform _baseTarget;

        public LayerMask PlayerBase => _playerBase;
        public Transform BaseTarget
        {
            get => _baseTarget;
            set => _baseTarget = value;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if ((_playerBase.value & (1 << other.gameObject.layer)) == 0)
                return;

            if (_baseTarget != null)
                return;
            _baseTarget = other.transform;

            _enemyActive.StateMachine.ChangeState(
                _enemyActive.EnemyAttackState
            );

            Debug.Log($"{other.name} Masuk deteksi");
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.transform != _baseTarget)
                return;

            _baseTarget = null;

            _enemyActive.StateMachine.ChangeState(_enemyActive.EnemyMoveState);
        }

        private void CheckTarget()
        {
            if (_baseTarget == null)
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
