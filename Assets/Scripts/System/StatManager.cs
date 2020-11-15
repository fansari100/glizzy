using UnityEngine;
using System;

/// <summary>
/// Manages the player's stats.
/// </summary>
public class StatManager : MonoBehaviour
{
    /// <summary>
    /// Represents the total number of Glizzies collected.
    /// </summary>
    /// <value>Gets/Sets the value of key "glizzies".</value>
    public static int Glizzies
    {
        get => PlayerPrefs.GetInt("glizzies", 0);
        set => PlayerPrefs.SetInt("glizzies", value);
    }

    /// <summary>
    /// Represents the best score the player achieved.
    /// </summary>
    /// <value>Gets/Sets the value of key "best".</value>
    public static int BestScore
    {
        get => PlayerPrefs.GetInt("best", 0);
        set => PlayerPrefs.SetInt("best", value);
    }

    /// <summary>
    /// Represents the name of the player's current Gobbler.
    /// </summary>
    /// <value>Gets/Sets the value of key "currentGobbler".</value>
    public static string CurrentGobbler
    {
        get => PlayerPrefs.GetString("currentGobbler", "Chad");
        set => PlayerPrefs.SetString("currentGobbler", value);
    }

    /// <summary>
    /// Represents the player's music mute status.
    /// </summary>
    /// <value>Gets/Sets the value of key musicMute".</value>
    public static int MusicMute
    {
        get => PlayerPrefs.GetInt("musicMute", 1);
        set => PlayerPrefs.SetInt("musicMute", value);
    }

    /// <summary>
    /// Represents the player's effect mute status.
    /// </summary>
    /// <value>Gets/Sets the value of key effectMute".</value>
    public static int EffectMute
    {
        get => PlayerPrefs.GetInt("effectMute", 1);
        set => PlayerPrefs.SetInt("effectMute", value);
    }

    /// <summary>
    /// Updates the stats based on the score at the end of the round.
    /// </summary>
    /// <param name="score">The number of Glizzies collected at the end of a round.</param>
    public static void SaveRound(int score)
    {
        BestScore = Mathf.Max(BestScore, score);
        Glizzies += score;
        PlayerPrefs.Save();
    }
}
