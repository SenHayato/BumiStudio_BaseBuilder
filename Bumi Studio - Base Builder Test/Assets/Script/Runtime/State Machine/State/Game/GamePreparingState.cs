using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class GamePreparingState : IState
    {
        private GameManager _gameManager;

        public GamePreparingState(GameManager gameManager)
        {
            this._gameManager = gameManager;
        }

        public void Enter()
        {
            _gameManager.GameState = GameState.Preparing;
            _gameManager.WaveSetUp();
            _gameManager.CountdownToStart();
        }

        public void Update()
        {
            
        }

        public void Exit()
        {

        }
    }
}
