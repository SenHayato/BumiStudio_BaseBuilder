using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class AudioService : SingletonPersistant<AudioService>
    {
        [Header("Audio Data")]
        [SerializeField] private AudioData audioData;

        [Header("Audio Source")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource soundSource;

        public void PlayMusic(MusicType musicType)
        {
            MusicList music = audioData.Musics.Find(m => m.MusicType == musicType);
            if (music == null)
                return;

            musicSource.clip = music.AudioClip;
            musicSource.Play();
        }

        public void PlaySound(SoundType soundType)
        {
            SoundEffectList sound = audioData.SoundEffects.Find(s => s.SoundType == soundType);
            if (sound == null)
                return;

            soundSource.PlayOneShot(sound.AudioClip);
        }
    }
}

