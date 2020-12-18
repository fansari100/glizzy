using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AchievementTracker : MonoBehaviour
{
    [SerializeField] private GameManager GameManager;
    [SerializeField] private Text AchievementText;
    [SerializeField] private GameObject AchievementPanel;
    [SerializeField] private int ScoreTarget = 100;
    [SerializeField] private int PowerTarget = 50;

    private int _prevCombo = 0;
    private int _state = 0;

    void Update()
    {
        AnimateAchievement();
        if (Player.Combo != _prevCombo)
        {
            AchievementText.text = Player.Combo + "x";
            AchievementText.fontSize = 100;
            AchievementPanel.SetActive(Player.Combo > 0);
            _state = 1;
            _prevCombo = Player.Combo;
        }
        SetColor();
        /*
        int score = GameManager.Score;
        if (score != _prevScore && score % ScoreTarget == 0)
        {
            _prevScore = score;
            StartAchievement(score + "x", true);
        }
        */
        /*
        switch(0)
        {
            case int n when StatManager.StinkCount == PowerTarget:
                StartAchievement("Strong Appetite", false);
                break;
            case int n when StatManager.BurnCount == PowerTarget:
                StartAchievement("Spicy Sizzler", false);
                break;
            case int n when StatManager.FreezeCount == PowerTarget:
                StartAchievement("Brain Freeze", false);
                break;
            case int n when StatManager.MagnetCount == PowerTarget:
                StartAchievement("Chick Magnet", false);
                break;
        }
        */
    }

    private void SetColor()
    {
        if (Player.Combo <= 51)
        {
            AchievementText.color = new Color32(255, (byte)(Player.Combo * 5), 0, 255);
        }
        else if (Player.Combo <=  102)
        {
            AchievementText.color = new Color32((byte)(510 - Player.Combo * 5), 255, 0, 255);
        }
        else if (Player.Combo <= 153)
        {
            AchievementText.color = new Color32(0, 255, (byte)(Player.Combo * 5 - 765), 255);
        }
        else if (Player.Combo <= 204)
        {
            AchievementText.color = new Color32(0, (byte)(1020 - Player.Combo * 5), 255, 255);
        }
        else if (Player.Combo <= 255)
        {
            AchievementText.color = new Color32((byte)(Player.Combo * 5 - 1275), 0, 255, 255);
        }
        else
        {
            AchievementText.color = new Color32(255, 0, 255, 255);
        }
    }

    private void AnimateAchievement()
    {
        switch (_state)
        {
            case 0:
                AchievementText.fontSize = Mathf.Max((int)(AchievementText.fontSize * 0.5f), 100);
                break;
            case 3:
                _state = 0;
                break;
            default:
                AchievementText.fontSize = (int)(AchievementText.fontSize * 1.5f);
                _state++;
                break;
        }
    }

    private void StartAchievement(string achievement, bool isRepeatable)
    {
        if (!StatManager.IsAchieved(achievement))
        {
            AchievementText.text = achievement;
            StartCoroutine(ShowPanel());
            if (!isRepeatable)
            {
                StatManager.Achieve(achievement);
            }
        }
    }

    private IEnumerator ShowPanel()
    {
        AchievementPanel.SetActive(true);
        yield return new WaitForSeconds(2);
        AchievementPanel.SetActive(false);
    }

    public void Reset()
    {
        _prevCombo = 0;
    }
}
