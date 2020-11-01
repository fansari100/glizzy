using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Base class for UI menu buttons.
/// </summary>
public class MenuButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private const float ShrinkScale = 0.9f;
    private const float GrowScale = 1.0F;

    [SerializeField] private RectTransform _rt;
    [SerializeField] private Image _image;
    [SerializeField] private bool _isToggle;
    [SerializeField] private string _playerPref;
    [SerializeField] private Sprite _onImage;
    [SerializeField] private Sprite _offImage;

    private bool _isEnabled;

    /// <summary>
    /// Configures the enabled state based on PlayerPrefs.
    /// </summary>
    void Awake()
    {
        _isEnabled = IsEnabled(_playerPref);
        _image.sprite = _isEnabled ? _onImage : _offImage;
    }

    /// <summary>
    /// Plays the button effect and shrink's the button's size.
    /// </summary>
    /// <param name="data"></param>
    public void OnPointerDown(PointerEventData data)
    {
        SetScale(ShrinkScale);
    }

    /// <summary>
    /// Returns the button to its original size.
    /// </summary>
    /// <param name="data"></param>
    public void OnPointerUp(PointerEventData data)
    {
        SetScale(GrowScale);
        ToggleImage();
    }

    /// <summary>
    /// Sets the localScale property of the button's RectTransform.
    /// </summary>
    /// <param name="scale">The float value to set the localScale to.</param>
    private void SetScale(float scale)
    {
        _rt.localScale = new Vector3(scale, scale, scale);
    }

    /// <summary>
    /// Checks whether the button is enabled based on PlayerPrefs.
    /// </summary>
    /// <param name="playerPref">The preference that determines the button's enabled state.</param>
    /// <returns>True if enabled. False if not enabled.</returns>
    private bool IsEnabled(string playerPref)
    {
        return Convert.ToBoolean(PlayerPrefs.GetInt(playerPref, 1));
    }

    private void ToggleImage()
    {
        if (_isToggle)
        {
            _isEnabled = !_isEnabled;
            _image.sprite = _isEnabled ? _onImage : _offImage;
        }
    }
}