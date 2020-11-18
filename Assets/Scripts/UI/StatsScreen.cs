using UnityEngine;
using UnityEngine.UI;

public class StatsScreen : MonoBehaviour
{
    [SerializeField] string[] Titles;
    [SerializeField] string[] Stats;
    [SerializeField] Text[] Texts;
    
    void Start()
    {
        SceneLoader.SetActive(gameObject.scene);

        for (int i = 0; i < Titles.Length; i++)
        {
            Texts[i].text = Titles[i] + " " + PlayerPrefs.GetInt(Stats[i], 0);
        }
    }
}
