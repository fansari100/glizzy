using UnityEngine;

public class SceneConfiguration : MonoBehaviour
{
    [SerializeField] private AudioClip SceneMusic; 
    void Awake()
    {
        AudioController.PlayMusic(SceneMusic);
    }
}
