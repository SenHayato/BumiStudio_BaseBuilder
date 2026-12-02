using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class BaseWeaponActive : Building, IDamagable
    {
        [Header("Weapon Data")]
        [SerializeField] private BaseWeaponData _baseWeaponData;
        public BaseWeaponType WeaponType;
        public BaseWeaponState WeaponState;
        public int Attack;
        public float AttackRange;
        public float AttackSpeed;

        [Header("Weapon Target")]
        public Transform EnemyTarget;
        [SerializeField] private GameObject _sprireRadarObj;

        #region StateMachine
        public StateMachine StateMachine;
        public WeaponIdleState WeaponIdle;
        public WeaponAttackState WeaponAttackState;
        public WeaponDestroyState weaponDestroyState;
        #endregion

        protected override void Awake()
        {
            _buildingData = _baseWeaponData;
            base.Awake();
        }

        private void SetUpData()
        {
            WeaponType = _baseWeaponData.WeaponType;

            Attack = _baseWeaponData.Attack;
            AttackRange = _baseWeaponData.AttackRange;
            AttackSpeed = _baseWeaponData.AttackSpeed;
        }

        private void SetUpStateMachine()
        {
            StateMachine = new StateMachine(this);

            WeaponIdle = new WeaponIdleState(this);
            weaponDestroyState = new WeaponDestroyState(this);
            WeaponAttackState = new WeaponAttackState(this);
        }

        private void Start()
        {
            SetUpData();
            SetUpStateMachine();
            ActivateWeapon(false);
            StateMachine.ChangeState(WeaponIdle);
        }

        // public override void TakeDamage(int damage)
        // {
        //     base.TakeDamage(damage);
        //     Health = Mathf.Clamp(Health - damage, 0, MaxHealth);

        //     if (Health <= 0)
        //     {
        //         WeaponDestroy();
        //     }
        // }

        public override void Death()
        {
            base.Death();
            WeaponDestroy();
        }
        
        private void WeaponDestroy()
        {
            StateMachine.ChangeState(weaponDestroyState);
        }

        private void Update()
        {
            StateMachine.Update();
        }

        #region State Method
        public void ActivateWeapon(bool trigger)
        {
            _sprireRadarObj.SetActive(trigger);
        }
        #endregion
    }
}
