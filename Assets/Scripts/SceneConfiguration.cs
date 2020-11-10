using UnityEngine;

/// <summary>
/// Handles logic to execute when a scene is loaded.
/// </summary>
public class SceneConfiguration : MonoBehaviour
{
    [SerializeField] private AudioClip SceneMusic; 

    /// <summary>
    /// Plays the scene's background music.
    /// </summary>
    void Awake()
    {
        AudioController.PlayMusic(SceneMusic);
    }
}
