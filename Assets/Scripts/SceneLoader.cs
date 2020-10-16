using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the game's scene management.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    /// <summary>
    /// Loads the MainMenu scene on startup.
    /// </summary>
    void Start()
    {
        Application.targetFrameRate = 30;
        SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
    }

    /// <summary>
    /// Switches to a new scene.
    /// </summary>
    /// <param name="sceneName">The name of the scene to switch to.</param>
    public static void SwitchScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync(SceneManager.GetSceneAt(SceneManager.sceneCount - 1));
        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
    }

    /// <summary>
    /// Sets a scene as the active scene.
    /// </summary>
    /// <param name="scene">The scene to set active.</param>
    public static void SetActive(Scene scene)
    {
        SceneManager.SetActiveScene(scene);
    }
}
