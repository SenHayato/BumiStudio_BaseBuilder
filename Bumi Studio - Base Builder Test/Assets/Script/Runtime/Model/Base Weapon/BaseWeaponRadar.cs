using UnityEngine;
using SenHayato.Core;
using System.Collections;

namespace SenHayato.Runtime
{
    public class BaseWeaponRadar : MonoBehaviour
    {
        [Header("Radar Component")]
        [SerializeField] private BaseWeaponActive _baseWeaponActive;
        [SerializeField] private LayerMask _enemyLayer;
        [SerializeField] private Transform _target;
        private float _castRadius;
        [SerializeField] private Transform _spriteRadar;
        [SerializeField] private bool _showRay = true;
        [SerializeField] private LineRenderer _bulletRenderer;
        [SerializeField] private Transform _weaponTransform;

        private SpriteRenderer _spriteRadarRenderer;
        private Vector3 _spriteRadarInitialScale;
        private float _spriteRadarInitialWorldWidth;

        private void Awake()
        {
            GetSpriteRadar();
        }

        private void GetSpriteRadar()
        {
             if (_spriteRadar == null)
                return;

            _spriteRadarRenderer = _spriteRadar.GetComponent<SpriteRenderer>();
            _spriteRadarInitialScale = _spriteRadar.localScale;

            if (_spriteRadarRenderer != null)
                _spriteRadarInitialWorldWidth = _spriteRadarRenderer.bounds.size.x;
        }

        private void Update()
        {
            DetectTarget();
            WeaponLookTarget();
        }

        private void WeaponLookTarget()
        {
            if (_target == null)
                return;

            Vector2 direction = _target.position - _weaponTransform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            _weaponTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void DetectTarget()
        {
            if (_baseWeaponActive == null)
            {
                ClearTarget();
                return;
            }

            float radius = GetRadius();
            UpdateSpriteRadar(radius);
            RaycastHit2D hit = Physics2D.CircleCast(transform.position,radius,Vector2.right,0f,
                            _enemyLayer);

            Transform closestTarget = null;
            if (hit.collider != null)
            {
                IDamagable damagable = hit.collider.GetComponentInParent<IDamagable>();
                if (damagable is Component damagableComponent)
                {
                    closestTarget = damagableComponent.transform;
                }
            }

            if (_showRay)
                DrawDebugCircle(transform.position, radius, closestTarget != null ? Color.green : Color.red);

            if (closestTarget == null)
            {
                ClearTarget();
                return;
            }

            SetTarget(closestTarget);
        }

        private void UpdateSpriteRadar(float radius)
        {
            if (_spriteRadar == null)
                return;

            float diameter = radius * 2f;

            if (_spriteRadarRenderer != null && _spriteRadarInitialWorldWidth > 0f)
            {
                float scaleMultiplier = diameter / _spriteRadarInitialWorldWidth;
                _spriteRadar.localScale = _spriteRadarInitialScale * scaleMultiplier;
                return;
            }
            _spriteRadar.localScale = new Vector3(diameter, diameter, _spriteRadarInitialScale.z);
        }

        private float GetRadius()
        {
            if (_castRadius > 0f)
                return _castRadius;

            return Mathf.Max(0f, _baseWeaponActive.AttackRange);
        }

        private Coroutine _damageLoop;
        private void SetTarget(Transform target)
        {
            if (_target != null)
                return;

            _target = target;
            _baseWeaponActive.EnemyTarget = target;
            _baseWeaponActive.StateMachine.ChangeState(_baseWeaponActive.WeaponAttackState);
            _damageLoop = StartCoroutine(GiveDamage(target.GetComponentInParent<IDamagable>()));
        }

        private void ClearTarget()
        {
            if (_target == null)
                return;
                
            StopCoroutine(_damageLoop);
            _damageLoop = null;
            _target = null;
            _bulletRenderer.enabled = false;

            if (_baseWeaponActive != null)
            {
                _baseWeaponActive.EnemyTarget = null;
                _baseWeaponActive.StateMachine.ChangeState(_baseWeaponActive.WeaponIdle);
            }
        }

        private static void DrawDebugCircle(Vector2 center, float radius, Color color)
        {
            const int segments = 32;
            float angleStep = 360f / segments;
            Vector2 previousPoint = center + Vector2.up * radius;

            for (int i = 1; i <= segments; i++)
            {
                float angle = angleStep * i * Mathf.Deg2Rad;
                Vector2 nextPoint = center + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
                Debug.DrawLine(previousPoint, nextPoint, color);
                previousPoint = nextPoint;
            }
        }

        private IEnumerator GiveDamage(IDamagable idamageable)
        {
            while (true)
            {
                if (_target == null)
                    yield break;

                idamageable.TakeDamage(_baseWeaponActive.Attack);
                AudioService.Instance.PlaySound(SoundType.Shoot);
                LineCastDebug(_baseWeaponActive.transform.position, _target.position);

                _bulletRenderer.enabled = true;
                yield return new WaitForSeconds(0.2f);
                _bulletRenderer.enabled = false;
                yield return new WaitForSeconds(Mathf.Max(0f, _baseWeaponActive.AttackSpeed - 0.2f));
            }
        }

        private void LineCastDebug(Vector2 start, Vector2 end)
        {
            _bulletRenderer.SetPosition(0, start);
            _bulletRenderer.SetPosition(1, end);
        }
    }
}
