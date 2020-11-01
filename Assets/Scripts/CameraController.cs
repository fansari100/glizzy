using UnityEngine;

/// <summary>
/// Controls camera behavior.
/// </summary>
public class CameraController : MonoBehaviour
{
    private static readonly Vector3 _screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
    /// <summary>
    /// Represents the screenbounds of the camera in world coordinates.
    /// </summary>
    public static Vector3 ScreenBounds => _screenBounds;

    /// <summary>
    /// Scales the camera based on the screen resolution.
    /// </summary>
    void Start () {
        float currentRatio = Screen.width / Screen.height;
        float targetRatio = 1080f / 1920f;
        float newRatio = targetRatio / currentRatio;
        Camera.main.orthographicSize = newRatio * Camera.main.orthographicSize;
    }
}