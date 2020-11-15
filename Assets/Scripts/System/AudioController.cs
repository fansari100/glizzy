using System.Collections.Generic;
using System;
using UnityEngine;

/// <summary>
/// Controller for the game's audio.
/// </summary>
public class AudioController : MonoBehaviour
{
    private static Dictionary<string, AudioSource> _audioSources;
    private static AudioController _instance;

    /// <summary>
    /// Represents the music AudioSource.
    /// </summary>
    private static AudioSource Music => _audioSources["music"];

    /// <summary>
    /// Represents the effect AudioSource.
    /// </summary>
    private static AudioSource Effect => _audioSources["effect"];

    /// <summary>
    /// Configures the music and effect AudioSource in the AudioController's children.
    /// </summary>
    void Awake()
    {
        _instance = this;
        _audioSources = new Dictionary<string, AudioSource>();
        _audioSources.Add("music", transform.Find("MusicSource").GetComponent<AudioSource>());
        _audioSources.Add("effect", transform.Find("EffectSource").GetComponent<AudioSource>());
        ConfigureSettings();
    }

    /// <summary>
    /// Configures the mute and volume settings of the AudioSources based on PlayerPrefs.
    /// </summary>
    private static void ConfigureSettings()
    {
        _audioSources["music"].mute = !Convert.ToBoolean(StatManager.MusicMute);
        _audioSources["effect"].mute = !Convert.ToBoolean(StatManager.EffectMute);
    }

    /// <summary>
    /// Plays an effect AudioClip.
    /// </summary>
    /// <param name="effect">The effect to play.</param>
    public static void PlayEffect(AudioClip effect)
    {
        Effect.clip = effect;
        Effect.PlayOneShot(effect);
    }

    /// <summary>
    /// Plays a an AudioClip with the music AudioSource.
    /// </summary>
    /// <param name="music">The clip to play.</param>
    public static void PlayMusic(AudioClip music)
    {
        StopMusic();
        Music.clip = music;
        Music.Play();
    }

    /// <summary>
    /// Replays the music AudioSource's AudioClip.
    /// </summary>
    public static void Reset()
    {
        Music.Play();
    }

    /// <summary>
    /// Stops the music AudioSource.
    /// </summary>
    public static void StopMusic()
    {
        Music.Stop();
    }

    /// <summary>
    /// Pauses/Unpauses the music AudioSource.
    /// </summary>
    /// <param name="isPause">Whether to pause or unpause.</param>
    public static void TogglePause(bool isPause)
    {
        if (isPause) {
            Music.Pause();
        }
        else {
            Music.UnPause();
        }
    }

    /// <summary>
    /// Mutes/Unmutes the input AudioSource.
    /// </summary>
    /// <param name="audioSource">The AudioSource to mute.</param>
    public static void ToggleMute(string audioSourceName)
    {
        AudioSource audioSource = _audioSources[audioSourceName];
        if (audioSourceName == "music")
        {
            StatManager.MusicMute = Convert.ToInt32(audioSource.mute);
        }
        else
        {
            StatManager.EffectMute = Convert.ToInt32(audioSource.mute);
        }
        audioSource.mute = !audioSource.mute;
        PlayerPrefs.Save();
    }
}