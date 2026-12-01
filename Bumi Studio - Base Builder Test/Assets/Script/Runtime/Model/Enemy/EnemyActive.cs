using System;
using System.Collections.Generic;
using System.Collections;
using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class EnemyActive : MonoBehaviour, IDamagable
    {
        [Header("Enemy Data")]
        [SerializeField] private UnitData _unitData;
        [SerializeField] private string _unitName;
        [SerializeField] private int _maxHealth;
        [SerializeField] private int _health;
        [SerializeField] private int _attackDamage;
        [SerializeField] private float _attackSpeed;
        [SerializeField] private float _attackRange;
        [SerializeField] private float _moveSpeed;
        [SerializeField] private bool _isLeft;
        public UnitState InState;

        public int AttackDamage => _attackDamage;
        public float AttackSpeed => _attackSpeed;
        public float AttackRange => _attackRange;

        [Header("Component")]
        [SerializeField] private Rigidbody2D _rigidBody;
        [SerializeField] private Transform _detectionPost;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        #region State Machine
        public StateMachine StateMachine;
        public EnemyIdleState EnemyIdleState;
        public EnemyAttackState EnemyAttackState;
        public EnemyDeadState EnemyDeadState;
        public EnemyMoveState EnemyMoveState;
        #endregion

        public bool IsLeft
        {
            get => _isLeft;
            set
            {
                _isLeft = value;
            }
        }

        private void Awake()
        {
            SetUpData();
        }

        private void SetUpData()
        {
            _unitName = _unitData.UnitName;
            _maxHealth = _unitData.Health;
            _health = _maxHealth;
            _attackDamage = _unitData.Attack;
            _attackRange = _unitData.AttackRange;
            _attackSpeed = _unitData.AttackSpeed;
            _moveSpeed = _unitData.Speed;

            _health = Mathf.Clamp(_health, 0, _maxHealth);
        }

        private void Start()
        {
            StateMachineSetUp();
            StateMachine.ChangeState(EnemyMoveState);
            AttackBoxToggler(false);
        }

        private void StateMachineSetUp()
        {
            StateMachine = new StateMachine(this);

            EnemyAttackState = new EnemyAttackState(this);
            EnemyIdleState = new EnemyIdleState(this);
            EnemyMoveState = new EnemyMoveState(this);
            EnemyDeadState = new EnemyDeadState(this);
        }

        public void TakeDamage(int damage)
        {
            _health -= damage;

            if (_health <= 0)
            {
                Death();
            }
        }

        private void Death()
        {
            StateMachine.ChangeState(EnemyDeadState);
        }

        public void DestroyEnemy()
        {
            Destroy(gameObject);
        }   

        private void OnDestroy()
        {
            GameManager.Instance.CheckEnemy();
        }

        private void Update()
        {
            StateMachine.Update();
        }

        private float _fallMultiplier = 2.5f;
        private void FixedUpdate()
        {
            GravityScale();
        }

        private void GravityScale()
        {
            if (_rigidBody.linearVelocity.y < 0)
            {
                _rigidBody.linearVelocity += Vector2.up * Physics2D.gravity.y
                    * (_fallMultiplier - 1) * Time.fixedDeltaTime;
            }
        }

        #region State Method
        public void Moving()
        {
            float direction = 1f;
            if (IsLeft)
            {
                direction *= -1;
                _spriteRenderer.flipX = true;
            }

            Vector3 scale = _detectionPost.localScale;
            scale.x = Mathf.Abs(scale.x) * direction;
            _detectionPost.localScale = scale;

            _rigidBody.linearVelocity = new Vector2(_moveSpeed * direction,
                        _rigidBody.linearVelocity.y);
        }

        private bool inAttacking;
        private Coroutine _attackCoroutine;
        public void Attack(bool isAttacking)
        {
            AttackBoxToggler(isAttacking);
        }

        // private IEnumerator AttackRate()
        // {
        //     while (inAttacking)
        //     {
        //         AttackBoxToggler(true);
        //         yield return new WaitForSeconds(_attackSpeed);
        //         AttackBoxToggler(false);
        //         yield return new WaitForSeconds(_attackSpeed);
        //     }
        // }

        private void AttackBoxToggler(bool isAttacking)
        {
            // _attackBox.SetActive(isAttacking);
        }
        #endregion
    }
}
