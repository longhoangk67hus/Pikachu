using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] private AudioSource _backgroundAudioSource;
    [SerializeField] private AudioSource _connectEffectAudioSource;
    
    [SerializeField] private AudioClip _backgroundAudioClip;
    [SerializeField] private AudioClip _connectEffectAudioClip;
    public void PlayBackgroundMusic()
    {
        _backgroundAudioSource.clip = _backgroundAudioClip; 
        if (!_backgroundAudioSource.isPlaying)
        {
            _backgroundAudioSource.Play();
        }
    }
    public void MuteBackgroundMusic()
    {
        // if active sound button is pressed, mute the background music
        if (_backgroundAudioSource.isPlaying) 
        {
            _backgroundAudioSource.Pause();
        }  
    }
}
