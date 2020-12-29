using UnityEngine;

/// <summary>
/// Container for Gobbler data in the Shop.
/// </summary>
public class Gobbler : MonoBehaviour
{
    [SerializeField] private string _name;
    [SerializeField] private int _price;
    [SerializeField] private Sprite _face;
    [SerializeField] private Sprite _eye;
    [SerializeField] private Sprite _mouth;
    [SerializeField] private Sprite _eyeBack;
    
    /// <summary>
    /// Represents the Gobbler's name.
    /// </summary>
    public string Name => _name;

    /// <summary>
    /// Represents the Gobbler's price.
    /// </summary>
    /// <value>Gets/Sets the Gobbler's price in PlayerPrefs.</value>
    public int Price
    {
        get => PlayerPrefs.GetInt(_name, _price);
        set => PlayerPrefs.SetInt(_name, value);
    }

    /// <summary>
    /// Represents the Gobbler's face sprite.
    /// </summary>
    public Sprite Face => _face;

    /// <summary>
    /// Represents the Gobbler's eye sprite.
    /// </summary>
    public Sprite Eye => _eye;

    /// <summary>
    /// Represents the Gobbler's back eye sprite.
    /// </summary>
    public Sprite EyeBack => _eyeBack;

    /// <summary>
    /// Represents the Gobbler's mouth sprite.
    /// </summary>
    public Sprite Mouth => _mouth;
}
