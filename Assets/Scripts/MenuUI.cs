using UnityEngine;

/// <summary>
/// Controls menu animations
/// </summary>
public class MenuUI : MonoBehaviour
{
    [SerializeField] private float FallSpeed = 160f;
    [SerializeField] private GameObject[] fallingObjects;
    private Vector2[] destinations;
    private RectTransform[] transforms;
    private bool hasTransitioned = false;
    private string sceneName = "";

    /// <summary>
    /// Configures the transition destinations of the menu objects.
    /// </summary>
    void OnEnable()
    {
        Configure();
    }

    /// <summary>
    /// Sets the transition destinations of the menu objects.
    /// </summary>
    void Configure()
    {
        destinations = new Vector2[fallingObjects.Length];
        transforms = new RectTransform[fallingObjects.Length];
        for (int i = 0; i < fallingObjects.Length; i++)
        {
            transforms[i] = fallingObjects[i].GetComponent<RectTransform>();
            Vector2 dest = transforms[i].anchoredPosition3D;
            destinations[i] = dest;
            transforms[i].anchoredPosition = new Vector2(dest.x, dest.y + Screen.height);
        }
    }

    /// <summary>
    /// Moves the menu objects to their destinations.
    /// </summary>
    void Update()
    {
        for (int i = 0; i < fallingObjects.Length; i++)
        {
            transforms[i].anchoredPosition = Vector2.MoveTowards(transforms[i].anchoredPosition, destinations[i], FallSpeed);
            if (transforms[i].anchoredPosition == destinations[i] && hasTransitioned)
            {
                SceneLoader.SwitchScene(sceneName);
                break;
            }
        }
    }

    /// <summary>
    /// Begins the transition animation for scene switching.
    /// </summary>
    /// <param name="sceneName"></param>
    public void Transition(string sceneName)
    {
        hasTransitioned = true;
        this.sceneName = sceneName;
        Fall();
    }

    /// <summary>
    /// Sets the menu objects' destinations to fall off the screen.
    /// </summary>
    public void Fall()
    {
        for (int i = 0; i < destinations.Length; i++)
        {
            destinations[i] = new Vector2(destinations[i].x, -Screen.height);
        }
    }
}