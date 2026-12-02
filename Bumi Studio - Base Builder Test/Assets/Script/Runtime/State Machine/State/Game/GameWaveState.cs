using UnityEngine;
using SenHayato.Core;
using System.Collections.Generic;

namespace SenHayato.Runtime
{
    public class GameWaveState : IState
    {
        private GameManager _gameManager;

        public GameWaveState(GameManager gameManager)
        {
            this._gameManager = gameManager;
        }

        public void Enter()
        {
            _gameManager.GameState = GameState.Wave;
            _gameManager.OnWave++;
            GameUI.Instance.WaveUpdate(_gameManager.OnWave);
            AudioService.Instance.PlaySound(SoundType.Wave);
        }

        public void Update()
        {
            
        }

        public void Exit()
        {
            _gameManager.EnemyIncreasing();
        }
    }
}
