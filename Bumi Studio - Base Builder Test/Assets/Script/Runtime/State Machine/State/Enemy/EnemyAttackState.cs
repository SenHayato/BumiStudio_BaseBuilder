using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class EnemyAttackState : IState
    {
        private EnemyActive _enemyActive;

        public EnemyAttackState(EnemyActive enemyActive)
        {
            this._enemyActive = enemyActive;
        }

        public void Enter()
        {
            _enemyActive.InState = UnitState.Attack;
        }

        public void Update()
        {

        }
        
        public void Exit()
        {
            
        }
    }
}
