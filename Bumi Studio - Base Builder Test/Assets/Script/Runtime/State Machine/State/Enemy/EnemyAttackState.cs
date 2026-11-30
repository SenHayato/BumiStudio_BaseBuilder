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
            _enemyActive.Attack(true);
        }

        public void Update()
        {

        }
        
        public void Exit()
        {
            _enemyActive.Attack(false);
        }
    }
}
