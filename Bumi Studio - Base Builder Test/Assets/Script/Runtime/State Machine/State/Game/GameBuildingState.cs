using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class GameBuildingState : IState
    {
        private GameManager _gameManager;

        public GameBuildingState(GameManager gameManager)
        {
            this._gameManager = gameManager;
        }

        public void Enter()
        {
            BaseManager.Instance.ApplyGravity(false);
            _gameManager.GameState = GameState.Building;
            _gameManager.GameResult = GameResult.OnProgress;
            BaseManager.Instance.GridToggler(true);
            BuildingUi.Instance.HudToggler(true, _gameManager.IsFirstWave);
            GameUI.Instance.HudToggler(false);
        }

        public void Update()
        {
            
        }

        public void Exit()
        {
            BuildingUi.Instance.HudToggler(true, _gameManager.IsFirstWave);
        }
    }
}
