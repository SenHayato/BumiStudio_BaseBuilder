using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class EnemyMoveState : IState
    {
        private EnemyActive _enemyActive;

        public EnemyMoveState(EnemyActive enemyActive)
        {
            this._enemyActive = enemyActive;
        }

        public void Enter()
        {
            _enemyActive.InState = UnitState.Move;
        }

        public void Update()
        {
            _enemyActive.Moving();
        }
        
        public void Exit()
        {
            
        }
    }
}
