using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class EnemyDeadState : IState
    {
        private EnemyActive _enemyActive;

        public EnemyDeadState(EnemyActive enemyActive)
        {
            this._enemyActive = enemyActive;
        }

        public void Enter()
        {
            _enemyActive.InState = UnitState.Dead;
            GameManager.Instance.CheckEnemy();
            _enemyActive.DestroyEnemy();
        }

        public void Update()
        {

        }
        
        public void Exit()
        {
            
        }
    }
}
