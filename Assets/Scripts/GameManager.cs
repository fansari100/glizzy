using UnityEngine;
using UnityEngine.UI;
using System;

/// <summary>
/// Manages the game's background logic.
/// </summary>
public class GameManager : MonoBehaviour
{
    [SerializeField] private Text ScoreText;
    [SerializeField] private GameObject RetryButton;
    [SerializeField] private AudioSource AudioSource;
    [SerializeField] private Player Player;
    [SerializeField] private GlizzySpawner GlizzySpawner;

    /// <summary>
    /// Represents the player's score.
    /// </summary>
    /// <value>Gets/Sets ScoreText.text</value>
    public int Score
    {
        get => Convert.ToInt32(ScoreText.text);
        set => ScoreText.text = value.ToString();
    }

    void Start()
    {
        Score = 0;
    }

    /// <summary>
    /// Ends the current stage.
    /// </summary>
    public void EndGame()
    {
        Player.IsActive = false;
        Time.timeScale = 0f;
        RetryButton.SetActive(true);
        AudioSource.Stop();
    }

    /// <summary>
    /// Restarts the stage.
    /// </summary>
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

    /// <summary>
    /// Destroys all Glizzies on the screen.
    /// </summary>
    private void ClearGlizzies()
    {
        GameObject[] glizzies = GameObject.FindGameObjectsWithTag("Glizzy");
        foreach (GameObject glizzy in glizzies)
        {
            GameObject.Destroy(glizzy);
        }
    }
}