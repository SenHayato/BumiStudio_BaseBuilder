using UnityEngine;

namespace SenHayato.Core
{
    [CreateAssetMenu(fileName = "BaseWeaponData", menuName = "Scriptable Objects/BaseWeaponData")]
    public class BaseWeaponData : BuildingData
    {
        [Header("Base Weapon Data")]
        public string WeaponName;
        public int Attack;
        public float AttackRange;
        public float AttackSpeed;
    }
}
