using UnityEngine;
using SenHayato.Core;
using System.Collections;

namespace SenHayato.Runtime
{
    public class VisualEffectService : SingletonPersistant<VisualEffectService>
    {
        [Header("Visual Effect Data")]
        [SerializeField] private VisualEffectData _visualEffectData;

        public void SpawnVisualEffect(VisualEffectType visualEffectType, Vector3 position)
        {
            VisualEffectList visualEffect = _visualEffectData.VisualEffects.Find
                    (v => v.VisualEffectType == visualEffectType);
            if (visualEffect == null)
                return;

            Instantiate(visualEffect.VisualPrefabs, position, Quaternion.identity);
        }

        private Camera _mainCamera;
        private Coroutine _cameraShakeCoroutine;

        [Header("Camera Shake")]
        [SerializeField] private float _cameraShakeDuration;
        [SerializeField] private float _cameraShakeMagnitude;
        [SerializeField] private float _cameraShakeRotation;

        private Vector3 _cameraShakeOriginalPosition;
        private Quaternion _cameraShakeOriginalRotation;
        private bool _isCameraShaking;

        public void CameraShake()
        {
            if (_cameraShakeCoroutine != null)
            {
                StopCoroutine(_cameraShakeCoroutine);
            }

            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
            }

            if (_mainCamera == null)
                return;

            if (_isCameraShaking)
            {
                _mainCamera.transform.localPosition = _cameraShakeOriginalPosition;
                _mainCamera.transform.localRotation = _cameraShakeOriginalRotation;
                _isCameraShaking = false;
            }

            _cameraShakeCoroutine = StartCoroutine(CameraShakeCoroutine());
        }

        private IEnumerator CameraShakeCoroutine()
        {
            Transform cameraTransform = _mainCamera.transform;
            _cameraShakeOriginalPosition = cameraTransform.localPosition;
            _cameraShakeOriginalRotation = cameraTransform.localRotation;
            _isCameraShaking = true;
            float elapsedTime = 0f;

            while (elapsedTime < _cameraShakeDuration)
            {
                float fade = 1f - elapsedTime / _cameraShakeDuration;
                Vector2 randomOffset = Random.insideUnitCircle * (_cameraShakeMagnitude * fade);

                cameraTransform.localPosition = _cameraShakeOriginalPosition + new Vector3(randomOffset.x, randomOffset.y, 0f);
                cameraTransform.localRotation = _cameraShakeOriginalRotation * Quaternion.Euler
                    (0f, 0f, Random.Range(-_cameraShakeRotation, _cameraShakeRotation) * fade);

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            cameraTransform.localPosition = _cameraShakeOriginalPosition;
            cameraTransform.localRotation = _cameraShakeOriginalRotation;
            _isCameraShaking = false;
            _cameraShakeCoroutine = null;
        }
    }
}
