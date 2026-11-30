using System;
using System.Collections.Generic;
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

        private void Start()
        {
            _detectionRenderer.enabled = false;
        }

        private Coroutine _damageLoop;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if ((_playerBase.value & (1 << other.gameObject.layer)) == 0)
                return;

            if (_baseTarget != null)
                return;
            _baseTarget = other.transform;
            _detectionRenderer.enabled = true;
            _damageLoop = StartCoroutine(GiveDamage(other.GetComponentInParent<IDamagable>()));
            _enemyActive.StateMachine.ChangeState(_enemyActive.EnemyAttackState);

            Debug.Log($"{other.name} Masuk deteksi");
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.transform != _baseTarget)
                return;

            _baseTarget = null;
            _detectionRenderer.enabled = false;

            _enemyActive.StateMachine.ChangeState(_enemyActive.EnemyMoveState);
            StopCoroutine(_damageLoop);
        }

        private void CheckTarget()
        {
            if (_baseTarget == null)
            {
                _enemyActive.StateMachine.ChangeState(_enemyActive.EnemyMoveState);
                _detectionRenderer.enabled = false;
            }
        }

        private void Update()
        {
            CheckTarget();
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
