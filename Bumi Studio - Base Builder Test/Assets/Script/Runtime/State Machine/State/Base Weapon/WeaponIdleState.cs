using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{

    public class WeaponIdleState : IState
    {
        private BaseWeaponActive _baseWeaponActive;

        public WeaponIdleState(BaseWeaponActive baseWeaponActive)
        {
            this._baseWeaponActive = baseWeaponActive;
        }

        public void Enter()
        {
            _baseWeaponActive.WeaponState = BaseWeaponState.Idle;
        }

        public void Update()
        {
            
        }

        public void Exit()
        {

        }
    }
}
