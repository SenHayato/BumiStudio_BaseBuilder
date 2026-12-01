using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class GameEndState : IState
    {
        private GameManager _gameManager;

        public GameEndState(GameManager gameManager)
        {
            this._gameManager = gameManager;
        }

        public void Enter()
        {
            _gameManager.GameState = GameState.End;
            _gameManager.CheckEndState();
        }

        public void Update()
        {
            
        }

        public void Exit()
        {

        }
    }
}
