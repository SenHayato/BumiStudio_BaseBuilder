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
        public void StartSpawner()
        {
            StopCoroutine(SpawnDuration());
            StartCoroutine(SpawnDuration());
        }
        
        private IEnumerator SpawnDuration()
        {
            float spawnTime = _spawnerDuration;
            while (_gameManager.EnemyRemaining > 0)
            {
                if (spawnTime > 0)
                {
                    spawnTime -= Time.deltaTime;
                }
                else
                {
                    spawnTime = _spawnerDuration;
                    SpawnEnemy();
                }
            }
            yield break;
        }
        
        private void SpawnEnemy()
        {
            int enemyNum = Random.Range(0, _enemyList.Count);
            EnemyActive enemy = Instantiate(_enemyList[enemyNum], transform.position, Quaternion.identity).GetComponent<EnemyActive>();
            enemy.IsLeft = _isLeft;
        }
    }
}
