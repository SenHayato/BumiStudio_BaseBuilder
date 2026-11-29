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
        public GameResult GameResult;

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

            GameBuildingState = new GameBuildingState(this);
            GamePreparingState = new GamePreparingState(this);
            GameCheckWaveState = new GameCheckWaveState(this);
            GameWaveState = new GameWaveState(this);
            GameEndState = new GameEndState(this);

            //Urutan Game State = Build, Prepare, CheckWave, Wave, CheckWave, End
        }

        private void SetUpData()
        {
            MaxWave = _gameData.MaxWave;
        }

        private void Start()
        {
            SetUpData();
            SetUpStateMachine();

            StateMachine.ChangeState(GameBuildingState);
        }

        private void Update()
        {
            StateMachine.Update();
        }

        #region  State Method
        public void WaveSetUp()
        {
            EnemyWave = _gameData.EnemyCount;
            EnemyRemaining = EnemyWave;
        }

        public void CheckWave()
        {
            if (OnWave < MaxWave)
            {
                StateMachine.ChangeState(GameWaveState);
            }
            else
            {
                StateMachine.ChangeState(GameEndState);
            }
        }

        public void EndState(GameResult resutl)
        {
            if (resutl == GameResult.Victory)
            {

            }
            else if (resutl == GameResult.Lose)
            {

            }
            else
            {
                return;
            }
        }
        #endregion
    }
}
