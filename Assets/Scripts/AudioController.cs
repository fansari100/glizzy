using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controller for the game's audio.
/// </summary>
public class AudioController : MonoBehaviour
{
    private static Dictionary<string, AudioSource> _audioSources;
    private static AudioController _instance;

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
    /// Plays the title music.
    /// </summary>
    void Start()
    {
        _audioSources["music"].Play();
    }

    /// <summary>
    /// Plays an effect AudioClip.
    /// </summary>
    /// <param name="effect">The effect to play.</param>
    public static void PlayEffect(AudioClip effect)
    {
        _audioSources["effect"].PlayOneShot(effect);
    }

    public static void Reset()
    {
        _audioSources["music"].Play();
    }

    public static void StopMusic()
    {
        _audioSources["music"].Stop();
        _audioSources["effect"].Play();
    }
}