using UnityEngine;
using SenHayato.Core;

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
    }
}