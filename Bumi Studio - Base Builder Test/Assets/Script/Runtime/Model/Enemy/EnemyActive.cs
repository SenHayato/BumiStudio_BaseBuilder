using System;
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
        [SerializeField] private int _attack;
        [SerializeField] private float _attackSpeed;
        [SerializeField] private float _attackRange;
        [SerializeField] private float _moveSpeed;
        [SerializeField] private bool _isLeft;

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
            _attack = _unitData.Attack;
            _attackRange = _unitData.AttackRange;
            _attackSpeed = _unitData.AttackSpeed;
            _moveSpeed = _unitData.Speed;

            _health = Mathf.Clamp(_health, 0, _maxHealth);
        }

        private void Start()
        {

        }

        public void TakeDamage(int damage)
        {
            _health -= damage;

            if (_health <= 0)
            {

                Invoke(nameof(Death), 0.3f);
            }
        }
        
        private void Death()
        {
            GameManager.Instance.CheckEnemy();
            Destroy(gameObject);
        }
    }
}
