using UnityEngine;
using UnityEngine.UI;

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
        get => _price;
    }

    public Sprite Image
    {
        get => _image;
    }
}
