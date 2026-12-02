using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{

    public class WeaponAttackState : IState
    {
        private BaseWeaponActive _baseWeaponActive;

        public WeaponAttackState(BaseWeaponActive baseWeaponActive)
        {
            this._baseWeaponActive = baseWeaponActive;
        }

        public void Enter()
        {
            _baseWeaponActive.WeaponState = BaseWeaponState.Attack;
            VisualEffectService.Instance.SpawnVisualEffect(VisualEffectType.Burst, _baseWeaponActive.transform.position);
        }

        public void Update()
        {
            
        }

        public void Exit()
        {

        }
    }
}
