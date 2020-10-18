using UnityEngine;

public class Gobbler : MonoBehaviour
{
    [SerializeField] private string _name;
    [SerializeField] private int _price;
    [SerializeField] private Sprite _face;
    [SerializeField] private Sprite _eye;
    [SerializeField] private Sprite _mouth;
    
    public string Name
    {
        get => _name;
    }

    public int Price
    {
        get => PlayerPrefs.GetInt(_name, _price);
        set => PlayerPrefs.SetInt(_name, value);
    }

    public Sprite Face
    {
        get => _face;
    }

    public Sprite Eye
    {
        get => _eye;
    }

    public Sprite Mouth
    {
        get => _mouth;
    }
}
