using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controller for the game's audio.
/// </summary>
public class AudioController : MonoBehaviour
{
    private static Dictionary<string, AudioSource> _audioSources;
    private static AudioController _instance;

    private static AudioSource Music
    {
        get => _audioSources["music"];
    }

    private static AudioSource Effect
    {
        get => _audioSources["effect"];
    }

    /// <summary>
    /// Configures the music and effect AudioSource in the AudioController's children.
    /// </summary>
    void Awake()
    {
        _instance = this;
        _audioSources = new Dictionary<string, AudioSource>();
        _audioSources.Add("music", transform.Find("MusicSource").GetComponent<AudioSource>());
        _audioSources.Add("effect", transform.Find("EffectSource").GetComponent<AudioSource>());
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

    public static void PlayMusic(AudioClip music)
    {
        StopMusic();
        Music.clip = music;
        Music.Play();
    }

    public static void Reset()
    {
        Music.Play();
    }

    public static void StopMusic()
    {
        Music.Stop();
    }

    public static void TogglePause(bool isPause)
    {
        if (isPause) {
            Music.Pause();
        }
        else {
            Music.UnPause();
        }
    }
}