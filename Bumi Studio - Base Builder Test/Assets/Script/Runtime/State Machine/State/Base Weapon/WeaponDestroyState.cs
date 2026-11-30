using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{

    public class WeaponDestroyState : IState
    {
        private BaseWeaponActive _baseWeaponActive;

        public WeaponDestroyState(BaseWeaponActive baseWeaponActive)
        {
            this._baseWeaponActive = baseWeaponActive;
        }

        public void Enter()
        {
            _baseWeaponActive.WeaponState = BaseWeaponState.Destroy;
        }

        public void Update()
        {
            
        }

        public void Exit()
        {

        }
    }
}
