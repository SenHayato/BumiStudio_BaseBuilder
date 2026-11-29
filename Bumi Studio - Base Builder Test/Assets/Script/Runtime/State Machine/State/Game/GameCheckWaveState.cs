using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class GameCheckWaveState : IState
    {
        private GameManager _gameManager;

        public GameCheckWaveState(GameManager gameManager)
        {
            this._gameManager = gameManager;
        }

        public void Enter()
        {
            _gameManager.GameState = GameState.CheckWave;
            _gameManager.CheckWave();
        }

        public void Update()
        {
            
        }

        public void Exit()
        {

        }
    }
}
