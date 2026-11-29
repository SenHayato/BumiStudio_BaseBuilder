using UnityEngine;

namespace SenHayato.Core
{
    [CreateAssetMenu(fileName = "UnitData", menuName = "Scriptable Objects/UnitData")]
    public class UnitData : ScriptableObject
    {
        [Header("Unit Data")]
        public string UnitName;
        public int Health;
        public int Attack;
        public float Speed;
        public float AttackRange;
        public float AttackSpeed;
    }
}
