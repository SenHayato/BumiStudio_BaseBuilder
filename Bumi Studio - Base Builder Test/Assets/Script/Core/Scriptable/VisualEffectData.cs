using System;
using System.Collections.Generic;
using UnityEngine;

namespace SenHayato.Core
{
    [Serializable]
    public class VisualEffectList
    {
        public VisualEffectType VisualEffectType;
        public GameObject VisualPrefabs;
    }
    
    [CreateAssetMenu(fileName = "VisualEffectData", menuName = "Scriptable Objects/VisualEffectData")]
    public class VisualEffectData : ScriptableObject
    {
        [Header("Visual Effect List")]
        public List<VisualEffectList> VisualEffects = new();
    }
}
