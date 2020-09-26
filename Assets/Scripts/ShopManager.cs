using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private Gobbler[] Gobblers;
    [SerializeField] private Text GobblerName;
    [SerializeField] private Image GobblerImage;
    [SerializeField] private Button GobblerButton;
    [SerializeField] private Text GobblerPrice;

    [SerializeField] private Text Glizzies;
    [SerializeField] private Button LeftButton;
    [SerializeField] private Button RightButton;

    private int _currentIndex;

    void Start()
    {
        AddListeners();
        InitializeGobbler();
        UpdateGobbler();
    }

    private void AddListeners()
    {
        LeftButton.onClick.AddListener(() => NextGobbler(1));
        RightButton.onClick.AddListener(() => NextGobbler(1));
    }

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

    private void NextGobbler(int increment)
    {
        _currentIndex = Mathf.Abs(_currentIndex + increment) % Gobblers.Length;
        UpdateGobbler();
    }

    private void UpdateGobbler()
    {
        Gobbler gobbler = Gobblers[_currentIndex];
        GobblerName.text = gobbler.Name;
        GobblerImage.sprite = gobbler.Image;

        string gobblerPrice = gobbler.Price.ToString();
        if (gobbler.Name == StatManager.CurrentGobbler)
        {
            gobblerPrice = "";
        }
        else if (gobbler.Price == 0)
        {
            gobblerPrice = "Select";
        }
        bool isButtonEnabled = gobblerPrice == "" ? false : true;

        GobblerPrice.text = gobblerPrice;
        GobblerButton.gameObject.SetActive(isButtonEnabled);
    }

    private void UpdateGlizzies()
    {
        Glizzies.text = StatManager.Glizzies.ToString();
    }
}
