using System;
using System.Collections.Generic;
using UnityEngine;

namespace SenHayato.Core
{
    [Serializable]
    public class SoundEffectList
    {
        public SoundType SoundType;
        public AudioClip AudioClip;
    }

    [Serializable]
    public class MusicList
    {
        public MusicType MusicType;
        public AudioClip AudioClip;
    }
    
    [CreateAssetMenu(fileName = "AudioData", menuName = "Scriptable Objects/AudioData")]
    public class AudioData : ScriptableObject
    {
        [Header("Sound Effect List")]
        public List<SoundEffectList> SoundEffects = new();

        [Header("Music List")]
        public List<MusicList> Musics = new();
    }
}
