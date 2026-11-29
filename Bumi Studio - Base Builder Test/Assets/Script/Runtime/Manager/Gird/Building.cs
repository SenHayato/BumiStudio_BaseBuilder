using SenHayato.Core;
using UnityEngine;

namespace SenHayato.Runtime
{
    public class Building : MonoBehaviour, IDamagable
    {
        [Header("Building Data")]
        [SerializeField] protected BuildingData _buildingData;
        [SerializeField] protected int _maxHealth;
        [SerializeField] protected int _health;

        protected int MaxHealth => _maxHealth;
        protected int Health
        {
            get => _health;
            set => _health = value;
        }

        [Header("Grid Data")]
        public Vector2Int GridPosition { get; private set; }
        public Vector2Int Size { get; private set; }

        public void Initialize(Vector2Int gridPosition, Vector2Int size)
        {
            GridPosition = gridPosition;
            Size = size;
        }
        
        protected virtual void Awake()
        {
            SetUp();
        }

        protected virtual void SetUp()
        {
            _maxHealth = _buildingData.Health;
            _health = _maxHealth;
        }

        public virtual void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health <= 0)
            {
                Death();
            }
        }
        
        public virtual void Death()
        {
            
        }
    }
}
