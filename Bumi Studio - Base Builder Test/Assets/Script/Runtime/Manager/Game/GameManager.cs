using System;
using System.Collections;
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
        public bool IsFirstWave = true;
        public int EnemyWave;
        public float EnemyMultiple;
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
            AudioService.Instance.PlayMusic(MusicType.Game);
            StateMachine.ChangeState(GameBuildingState);
        }

        public void FirstWave()
        {
            if (!IsFirstWave)
                return;

            IsFirstWave = false;
        }

        private void Update()
        {
            StateMachine.Update();
        }

        #region  State Method
        public void WaveSetUp()
        {
            if (!IsFirstWave)
                return;
            EnemyWave = _gameData.EnemyCount;
            EnemyMultiple = _gameData.EnemyIncrease;
            EnemyRemaining = EnemyWave;
        }

        //Panggil di Play Button di Game UI
        public void ChangeToPreparing()
        {
            StateMachine.ChangeState(GamePreparingState);
        }

        bool isCountdown = false;
        float countValue = 3.99f;
        public void CountdownToStart()
        {
            isCountdown = true;
            StartCoroutine(Countdown());
        }

        private IEnumerator Countdown()
        {
            float countdown = countValue;
            while (countdown > 0f)
            {
                countdown -= Time.deltaTime;
                GameUI.Instance.CountdownUpdate(countdown);
                // Debug.Log($"Countdown {countdown}");
                yield return null;
            }

            isCountdown = false;
            StartWave();
        }

        //Check Musuh yang tersisa ketika wave selesai, bisa di invoke beberapa detik / ketika musuh dihancurkan
        public void CheckEnemy()
        {
            EnemyActive[] enemyActives = FindObjectsByType<EnemyActive>(FindObjectsInactive.Exclude,
                    FindObjectsSortMode.None
                );

            int enemyOnGame = enemyActives.Length;

            if (EnemyRemaining <= 0 && enemyOnGame <= 0)
            {
                CheckWave();
            }
        }

        private void StartWave()
        {
            StateMachine.ChangeState(GameWaveState);
            EnemyRemaining = EnemyWave;
            GameUI.Instance.EnemyRemainingUpdate(EnemyRemaining);
            ActivateSpawner();
            ActivateBaseWeapon();
        }

        private void ActivateSpawner()
        {
            EnemySpawnerActive[] enemySpawners = FindObjectsByType<EnemySpawnerActive>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            foreach (var spawner in enemySpawners)
            {
                spawner.StartSpawner();
            }
        }
        
        private void ActivateBaseWeapon()
        {
            BaseWeaponActive[] baseWeapons = FindObjectsByType<BaseWeaponActive>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            foreach (var weapon in baseWeapons)
            {
                weapon.ActivateWeapon(true);
            }
        }

        //Mungkin bisa ubah private dan hanya jalan ketika musuh dihancurkan
        public void CheckWave()
        {
            if (OnWave < MaxWave)
            {
                StateMachine.ChangeState(GameBuildingState);
            }
            else
            {
                GameVictory();
                StateMachine.ChangeState(GameEndState);
            }
        }
        
        public void EnemyIncreasing()
        {
            EnemyWave *= (int)EnemyMultiple;
            EnemyRemaining = EnemyWave;
        }

        //Panggil ketika core hancur atau ketika end game state
        public void CheckEndState()
        {
            EndState(GameResult);
        }

        private void EndState(GameResult resutl)
        {
            if (resutl == GameResult.Victory)
            {
                GameUI.Instance.GameOverUpdate("Victory");
            }
            else if (resutl == GameResult.Lose)
            {
                GameUI.Instance.GameOverUpdate("Better Luck Next Time");
            }
            else
            {
                return;
            }
        }

        public void GameVictory()
        {
            if (GameResult == GameResult.Victory)
                return;

            GameResult = GameResult.Victory;
            StateMachine.ChangeState(GameEndState);
        }

        public void GameOver()
        {
            if (GameResult == GameResult.Lose)
                return;

            GameResult = GameResult.Lose;
            StateMachine.ChangeState(GameEndState);
        }
        #endregion
        // #region Testing
        
        // #endregion
    }
}
