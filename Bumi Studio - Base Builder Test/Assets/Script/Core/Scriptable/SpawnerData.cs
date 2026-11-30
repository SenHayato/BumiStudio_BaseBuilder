using System.Collections.Generic;
using UnityEngine;

namespace SenHayato.Core
{
    [CreateAssetMenu(fileName = "SpawnerData", menuName = "Scriptable Objects/SpawnerData")]
    public class SpawnerData : ScriptableObject
    {
        [Header("Spawner Data")]
        public float SpawnerInterval;
        public List<GameObject> EnemyList;
    }
}
