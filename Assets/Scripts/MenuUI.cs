using UnityEngine;
using System.Collections;

public class MenuUI : MonoBehaviour
{
    [SerializeField] private float FallSpeed = 160f;
    [SerializeField] GameObject[] fallingObjects;
    Vector2[] destinations;
    RectTransform[] transforms;
    bool hasTransitioned = false;
    string sceneName = "";

    void OnEnable()
    {
        Configure();
    }

    void Configure()
    {
        destinations = new Vector2[fallingObjects.Length];
        transforms = new RectTransform[fallingObjects.Length];
        for (int i = 0; i < fallingObjects.Length; i++)
        {
            transforms[i] = fallingObjects[i].GetComponent<RectTransform>();
            Vector2 dest = transforms[i].anchoredPosition3D;
            destinations[i] = dest;
            transforms[i].anchoredPosition = new Vector2(dest.x, dest.y + 1920f);
        }
    }

    void Update()
    {
        for (int i = 0; i < fallingObjects.Length; i++)
        {
            transforms[i].anchoredPosition = Vector2.MoveTowards(transforms[i].anchoredPosition, destinations[i], FallSpeed);
            if (transforms[i].anchoredPosition == destinations[i] && hasTransitioned)
            {
                SceneLoader.SwitchScene(sceneName);
            }
        }
    }

    public void Transition(string sceneName)
    {
        hasTransitioned = true;
        this.sceneName = sceneName;
        Fall();
    }

    public void Fall()
    {
        for (int i = 0; i < destinations.Length; i++)
        {
            destinations[i] = new Vector2(destinations[i].x, -1920f);
        }
    }
}