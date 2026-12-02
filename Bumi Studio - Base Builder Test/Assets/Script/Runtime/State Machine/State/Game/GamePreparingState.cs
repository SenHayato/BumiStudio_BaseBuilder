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
            GameUI.Instance.HudToggler(true);
            GameUI.Instance.CountdownToggler(true);
            _gameManager.GameState = GameState.Preparing;
            _gameManager.WaveSetUp();
            _gameManager.CountdownToStart();
            BuildingUi.Instance.HudToggler(false, _gameManager.IsFirstWave);
            _gameManager.FirstWave();
        }
        public void Update()
        {

        }

        public void Exit()
        {
            GameUI.Instance.CountdownToggler(false);
        }
    }
}
