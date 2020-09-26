using UnityEngine;

public class Gobbler : MonoBehaviour
{
    [SerializeField] private string _name;
    [SerializeField] private int _price;
    [SerializeField] private Sprite _image;
    
    public string Name
    {
        get => _name;
    }

    public int Price
    {
        get => PlayerPrefs.GetInt(_name, _price);
        set => PlayerPrefs.SetInt(_name, value);
    }

    public Sprite Image
    {
        get => _image;
    }
}
