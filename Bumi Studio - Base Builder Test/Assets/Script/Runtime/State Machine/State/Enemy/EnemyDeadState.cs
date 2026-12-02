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
            AudioService.Instance.PlaySound(SoundType.Death);
            GameManager.Instance.CheckEnemy();
            VisualEffectService.Instance.SpawnVisualEffect(VisualEffectType.Explosion, _enemyActive.transform.position);
            VisualEffectService.Instance.CameraShake();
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
