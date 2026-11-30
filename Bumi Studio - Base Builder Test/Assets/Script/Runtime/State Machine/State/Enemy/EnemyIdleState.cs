using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class EnemyIdleState : IState
    {
        private EnemyActive _enemyActive;

        public EnemyIdleState(EnemyActive enemyActive)
        {
            this._enemyActive = enemyActive;
        }

        public void Enter()
        {

        }

        public void Update()
        {

        }
        
        public void Exit()
        {
            
        }
    }
}
