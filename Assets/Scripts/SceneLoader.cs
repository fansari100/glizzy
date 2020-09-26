using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the game's scene management.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    /// <summary>
    /// Switches to a new scene.
    /// </summary>
    /// <param name="sceneName">The name of the scene to switch to.</param>
    public void SwitchScene(string sceneName)
    {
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
