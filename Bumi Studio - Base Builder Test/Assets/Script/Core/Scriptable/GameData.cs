using UnityEngine;

namespace SenHayato.Core
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Scriptable Objects/GameData")]
    public class GameData : ScriptableObject
    {
        public int MaxWave;
        public int EnemyCount;
        public float EnemyIncrease;
    }
}
