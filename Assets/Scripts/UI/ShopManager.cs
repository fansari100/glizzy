using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the shop's logic and UI.
/// </summary>
public class ShopManager : MonoBehaviour
{
    [SerializeField] private Gobbler[] Gobblers;
    [SerializeField] private Text GobblerName;
    [SerializeField] private Image GobblerFace;
    [SerializeField] private Image GobblerMouth;
    [SerializeField] private Image GobblerEye;
    [SerializeField] private Image GobblerEyeBack;
    [SerializeField] private Button GobblerButton;
    [SerializeField] private Text GobblerPrice;

    [SerializeField] private Text Glizzies;
    [SerializeField] private Button LeftButton;
    [SerializeField] private Button RightButton;

    private int _currentIndex;

    /// <summary>
    /// Configures listeners and loads the initial interface.
    /// </summary>
    void Start()
    {
        SceneLoader.SetActive(gameObject.scene);
        AddListeners();
        InitializeGobbler();
        UpdateInterface();
    }

    /// <summary>
    /// Adds listeners to the shop's UI components.
    /// </summary>
    private void AddListeners()
    {
        LeftButton.onClick.AddListener(delegate {NextGobbler(-1); UpdateGobbler();});
        RightButton.onClick.AddListener(delegate {NextGobbler(1); UpdateGobbler();});
        GobblerButton.onClick.AddListener(delegate {ChooseGobbler(); UpdateInterface( );});
    }

    /// <summary>
    /// Handles Gobbler selection.
    /// </summary>
    private void ChooseGobbler()
    {
        switch (GobblerPrice.text)
        {
            case "Choose":
                SaveGobbler();
                break;
            default:
                StatManager.Glizzies -= Gobblers[_currentIndex].Price;
                // Price of 0 == purchased.
                Gobblers[_currentIndex].Price = 0;
                SaveGobbler();
                break;
        }
    }

    /// <summary>
    /// Saves the current Gobbler into the player's preferences.
    /// </summary>
    private void SaveGobbler()
    {
        StatManager.CurrentGobbler = Gobblers[_currentIndex].Name;
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Updates the current Gobbler UI information.
    /// </summary>
    private void UpdateGobbler()
    {
        Gobbler gobbler = Gobblers[_currentIndex];
        GobblerName.text = gobbler.Name;
        GobblerFace.sprite = gobbler.Face;
        GobblerMouth.sprite = gobbler.Mouth;
        GobblerEye.sprite = gobbler.Eye;
        GobblerEyeBack.sprite = gobbler.EyeBack;

        string gobblerPrice = gobbler.Price.ToString();
        if (gobbler.Name == StatManager.CurrentGobbler)
        {
            gobblerPrice = "";
        }
        else if (gobbler.Price == 0)
        {
            gobblerPrice = "Choose";
        }
        // Hide button if Gobbler is current.
        bool isButtonActive = gobblerPrice == "" ? false : true;
        // Disable button if cannot purchase.
        bool isButtonEnabled = gobbler.Price <= StatManager.Glizzies ? true : false;

        GobblerPrice.text = gobblerPrice;
        GobblerButton.gameObject.SetActive(isButtonActive);
        GobblerButton.enabled = isButtonEnabled;
    }

    /// <summary>
    /// Shifts the current Gobbler to the next Gobbler.
    /// </summary>
    /// <param name="increment">The indices + direction to shift.</param>
    private void NextGobbler(int increment)
    {
        _currentIndex = (_currentIndex + Gobblers.Length + increment) % Gobblers.Length;
    }

    /// <summary>
    /// Uodates the UI display of the player's Glizzies.
    /// </summary>
    private void UpdateGlizzies()
    {
        Glizzies.text = StatManager.Glizzies.ToString();
    }

    /// <summary>
    /// Displays the player's current Gobbler.
    /// </summary>
    private void InitializeGobbler()
    {
        string currentGobbler = StatManager.CurrentGobbler;
        for (int i = 0; i < Gobblers.Length; i++)
        {
            Gobbler gobbler = Gobblers[i];
            if (gobbler.Name == currentGobbler) {
                _currentIndex = i;
                break;
            }
        }
    }

    /// <summary>
    /// Updates the UI compnents.
    /// </summary>
    private void UpdateInterface()
    {
        UpdateGobbler();
        UpdateGlizzies();
    }
}
