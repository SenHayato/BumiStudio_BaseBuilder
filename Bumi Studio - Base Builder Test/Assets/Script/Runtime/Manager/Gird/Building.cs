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

        [Header("Rigidbody")]
        [SerializeField] private Rigidbody2D _rigidBody;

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
            ApplyGravity(false);
        }

        public void ApplyGravity(bool toggler)
        {
            if (toggler)
            {
                _rigidBody.bodyType = RigidbodyType2D.Dynamic;
            }
            else
            {
                _rigidBody.bodyType = RigidbodyType2D.Static;
            }
        }

        public virtual void TakeDamage(int damage)
        {
            Health -= damage;
            VisualEffectService.Instance.SpawnVisualEffect(VisualEffectType.Spark, transform.position);

            if (Health <= 0)
            {
                Death();
            }
        }
        
        public virtual void Death()
        {
            VisualEffectService.Instance.SpawnVisualEffect(VisualEffectType.Explosion,
                        transform.position);
            AudioService.Instance.PlaySound(SoundType.Destroy);
            Destroy(gameObject);
        }
    }
}
