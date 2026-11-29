using UnityEngine;

namespace SenHayato.Core
{
    [CreateAssetMenu(fileName = "BaseWeaponData", menuName = "Scriptable Objects/BaseWeaponData")]
    public class BaseWeaponData : ScriptableObject
    {
        [Header("Base Weapon Data")]
        public int Health;
        public string WeaponName;
        public BaseWeaponType WeaponType;
        public int Attack;
        public float AttackRange;
        public float AttackSpeed;
        public Vector2Int cellSize;
    }
}
