using UnityEngine;
using SenHayato.Core;
using System.Runtime.InteropServices;
using UnityEngine.EventSystems;

namespace SenHayato.Runtime
{
    public class BaseWeaponActive : MonoBehaviour, IDamagable
    {
        [Header("Weapon Data")]
        [SerializeField] private BaseWeaponData _baseWeaponData;
        public string WeaponName;
        public int MaxHealth;
        public int Health;
        public BaseWeaponType WeaponType;
        public BaseWeaponState WeaponState;
        public int Attack;
        public float AttackRange;
        public float AttackSpeed;

        [Header("Weapon Target")]
        public Transform EnemyTarget;

        #region StateMachine
        public StateMachine StateMachine;
        public WeaponIdleState WeaponIdle;
        #endregion

        private void SetUpData()
        {
            MaxHealth = Mathf.Max(0, _baseWeaponData.Health);
            Health = MaxHealth;

            WeaponName = _baseWeaponData.WeaponName;
            WeaponType = _baseWeaponData.WeaponType;

            Attack = _baseWeaponData.Attack;
            AttackRange = _baseWeaponData.AttackRange;
            AttackSpeed = _baseWeaponData.AttackSpeed;
        }

        private void SetUpStateMachine()
        {
            StateMachine = new StateMachine(this);

            WeaponIdle = new WeaponIdleState(this);
        }

        private void Start()
        {
            SetUpData();
            SetUpStateMachine();
        }

        public void TakeDamage(int damage)
        {
            Health = Mathf.Clamp(Health - damage, 0, MaxHealth);

            if (Health <= 0)
            {
                WeaponDestroy();
            }
        }
        
        private void WeaponDestroy()
        {
            WeaponState = BaseWeaponState.Destroy;
            Destroy(this, 0.5f);
        }

        private void Update()
        {
            StateMachine.Update();
        }

        #region Method
        public void SetTarget()
        {
            
        }
        #endregion
    }
}
