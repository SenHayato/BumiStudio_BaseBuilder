using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class EnemyActive : MonoBehaviour
    {
        [Header("Enemy Data")]
        [SerializeField] private UnitData _unitData;
        [SerializeField] private bool _isLeft;

        public bool IsLeft
        {
            get => _isLeft;
            set
            {
                _isLeft = value;
            }
        }
    }
}
