using UnityEngine;
using UnityEngine.UI;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Text ScoreText;
    [SerializeField] private GameObject RetryButton;
    [SerializeField] private AudioSource AudioSource;
    [SerializeField] private Player Player;
    [SerializeField] private GlizzySpawner GlizzySpawner;

    public int Score
    {
        get => Convert.ToInt32(ScoreText.text);
        set => ScoreText.text = value.ToString();
    }

    void Start()
    {
        Score = 0;
    }

    public void EndGame()
    {
        Player.IsActive = false;
        Time.timeScale = 0f;
        RetryButton.SetActive(true);
        AudioSource.Stop();
    }

    public void ResetGame()
    {
        GlizzySpawner.Reset();
        ClearGlizzies();
        Score = 0;
        RetryButton.SetActive(false);
        AudioSource.Play();
        Player.Reset();
        Time.timeScale = 1f;
    }

    private void ClearGlizzies()
    {
        GameObject[] glizzies = GameObject.FindGameObjectsWithTag("Glizzy");
        foreach (GameObject glizzy in glizzies)
        {
            GameObject.Destroy(glizzy);
        }
    }
}