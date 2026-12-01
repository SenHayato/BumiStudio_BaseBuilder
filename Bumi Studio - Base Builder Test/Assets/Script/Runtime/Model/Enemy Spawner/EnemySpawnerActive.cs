using UnityEngine;
using SenHayato.Core;
using System.Collections.Generic;
using System.Collections;

namespace SenHayato.Runtime
{
    public class EnemySpawnerActive : MonoBehaviour
    {
        [Header("Spawner Data")]
        [SerializeField] private SpawnerData _spawnerData;
        [SerializeField] private float _spawnerDuration;
        [SerializeField] private float _spawnTime;
        [SerializeField] private List<GameObject> _enemyList;
        [SerializeField] private bool _isLeft; //Indikasi jika musush harus bergerak ke kiri

        [Header("Reference")]
        [SerializeField] private GameManager _gameManager;

        private void Awake()
        {
            SetUp();
        }

        void Start()
        {
            _gameManager = GameManager.Instance;
        }

        private void SetUp()
        {
            _spawnerDuration = _spawnerData.SpawnerInterval;
            _enemyList = _spawnerData.EnemyList;
        }

        //Panggil ketika wave start (State Game Manager), perhatikan ketika play mode
        private Coroutine _spawnCoroutine;

        public void StartSpawner()
        {
            if (_spawnCoroutine != null)
                StopCoroutine(_spawnCoroutine);

            _spawnCoroutine = StartCoroutine(SpawnDuration());
        }
        
        private IEnumerator SpawnDuration()
        {
            _spawnTime = _spawnerDuration;
            while (_gameManager.EnemyRemaining > 0)
            {
                _spawnTime -= Time.deltaTime;

                if (_spawnTime <= 0)
                {
                    _spawnTime = _spawnerDuration;
                    SpawnEnemy();
                }

                yield return null;
            }
        }
        
        private void SpawnEnemy()
        {
            int enemyNum = Random.Range(0, _enemyList.Count);
            EnemyActive enemy = Instantiate(_enemyList[enemyNum], transform.position, Quaternion.identity).GetComponent<EnemyActive>();
            enemy.IsLeft = _isLeft;
            if (_gameManager.EnemyRemaining > 0)
            {
                _gameManager.EnemyRemaining--;
                GameUI.Instance.EnemyRemainingUpdate(_gameManager.EnemyRemaining);
            }
        }
    }
}
