using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

/// <summary>
/// Manages the game's background logic.
/// </summary>
public class GameManager : MonoBehaviour
{
    [SerializeField] private Text ScoreText;
    [SerializeField] private GameObject GameOver;
    [SerializeField] private Text BestScoreText;
    [SerializeField] private Text CurrentScoreText;
    [SerializeField] private Player Player;
    [SerializeField] private GlizzySpawner GlizzySpawner;
    [SerializeField] private GameObject PauseScreen;
    [SerializeField] private Button PauseButton;
    [SerializeField] private AudioClip GameOverEffect;
    [SerializeField] private AchievementTracker AchievementTracker;
    
    /// <summary>
    /// Represents the counts of each Glizzy.Type on screen.
    /// </summary>
    /// <value>Gets/Sets ActiveGlizzies.</value>
    public Dictionary<Glizzy.Type, int> ActiveGlizzies{get; private set;}

    /// <summary>
    /// Represents the player's score.
    /// </summary>
    /// <value>Gets/Sets ScoreText.text</value>
    public int Score
    {
        get => Convert.ToInt32(ScoreText.text);
        set => ScoreText.text = value.ToString();
    }

    /// <summary>
    /// Represents whether the game has ended.
    /// </summary>
    /// <value>Gets/Sets IsEnded.</value>
    public bool IsActive {get; private set;}

    /// <summary>
    /// Initializes the score and Glizzy types for ActiveGlizzies.
    /// </summary>
    void Start()
    {
        Time.timeScale = 1f;
        SceneLoader.SetActive(gameObject.scene);
        IsActive = true;
        InitializeActiveGlizzies();
        Score = 0;
    }

    /// <summary>
    /// Initializes the counts for each Glizzy.Type.
    /// </summary>
    private void InitializeActiveGlizzies()
    {
        ActiveGlizzies = new Dictionary<Glizzy.Type, int>();
        foreach (Glizzy.Type type in Enum.GetValues(typeof(Glizzy.Type)))
        {
            ActiveGlizzies[type] = 0;
        }
    }

    /// <summary>
    /// Ends the current stage.
    /// </summary>
    public void EndGame()
    {
        SetInactive();
        AudioController.StopMusic();
        AudioController.PlayEffect(GameOverEffect);
        PauseButton.enabled = false;
        UpdateStats();
        BestScoreText.text = "Best: " + StatManager.BestScore.ToString();
        CurrentScoreText.text = Score + "";
        GameOver.SetActive(true);
    }

    /// <summary>
    /// Restarts the stage.
    /// </summary>
    public void ResetGame()
    {
        AudioController.Reset();
        GlizzySpawner.Reset();
        Player.Reset();
        AchievementTracker.Reset();
        Reset();
    }

    /// <summary>
    /// Destroys all Glizzies on the screen.
    /// </summary>
    private void ClearGlizzies()
    {
        foreach (Glizzy glizzy in GameObject.FindObjectsOfType<Glizzy>())
        {
            GameObject.Destroy(glizzy.gameObject);
        }
    }

    /// <summary>
    /// Sets the state of the game to be inactive.
    /// </summary>
    private void SetInactive()
    {
        IsActive = false;
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Sets the state of the game to be active;
    /// </summary>
    private void SetActive()
    {
        IsActive = true;
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Pauses the game.
    /// </summary>
    public void PauseGame()
    {
        SetInactive();
        PauseButton.enabled = false;
        PauseScreen.SetActive(true);
    }

    /// <summary>
    /// Unpauses the game.
    /// </summary>
    public void UnpauseGame()
    {
        PauseButton.enabled = true;
        PauseScreen.SetActive(false);
        SetActive();
    }

    private void UpdateStats()
    {
        StatManager.BestCombo = Mathf.Max(StatManager.BestCombo, Player.Combo);
        StatManager.SaveRound(Score);
    }

    /// <summary>
    /// Resets the game system's status.
    /// </summary>
    private void Reset()
    {
        Score = 0;
        ClearGlizzies();
        GameOver.SetActive(false);
        PauseButton.enabled = true;
        InitializeActiveGlizzies();
        SetActive();
    }
}