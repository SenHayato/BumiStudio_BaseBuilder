using System;
using SenHayato.Core;
using UnityEditorInternal;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class GameManager : Singleton<GameManager>
    {
        [Header("Game Info")]
        [SerializeField] private GameData _gameData;
        public GameState GameState;
        public int MaxWave;
        public int OnWave;
        public int EnemyWave;
        public int EnemyRemaining;

        #region State Machine
        public StateMachine StateMachine;
        public GameBuildingState GameBuildingState;
        public GamePreparingState GamePreparingState;
        public GameWaveState GameWaveState;
        public GameCheckWaveState GameCheckWaveState;
        public GameEndState GameEndState;
        #endregion

        private void SetUpStateMachine()
        {
            StateMachine = new StateMachine(this);

            //state
        }

        private void SetUpData()
        {
            MaxWave = _gameData.MaxWave;
            EnemyWave = _gameData.EnemyCount;
            EnemyRemaining = EnemyWave;
        }

        private void Start()
        {
            SetUpData();
            SetUpStateMachine();
        }

        private void Update()
        {
            StateMachine.Update();
        }
    }
}
