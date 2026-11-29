using UnityEngine;

namespace SenHayato.Core
{
    [CreateAssetMenu(fileName = "BuildingData", menuName = "Scriptable Objects/Building Data")]
    public class BuildingData : ScriptableObject
    {
        [Header("Building Information")]
        public string BuildingName;
        public BaseWeaponType WeaponType;
        public int Health;

        [Header("Prefab")]
        public GameObject BuildingPrefab;
        public GameObject PreviewPrefab;

        [Header("Grid Size")]
        public Vector2Int Size = Vector2Int.one;
    }
}

