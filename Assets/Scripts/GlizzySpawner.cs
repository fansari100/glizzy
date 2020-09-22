using UnityEngine;
using System.Collections;

public class GlizzySpawner : MonoBehaviour
{
    [SerializeField] private GameObject GlizzyPrefab;
    [SerializeField] private Player Player;
    [SerializeField] private float Border;

    public static Vector3 ScreenBounds {get; set;}

    private float spawnTime = 0f;
    private float playTime = 0f;
    private float spawnGap = 0.5f;

    void Start()
    {
        ScreenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
    }

    void Update()
    {
        playTime += Time.deltaTime;
        spawnTime += Time.deltaTime;
        spawnGap = 0.5f - (playTime / 300f);
        if (spawnTime >= spawnGap)
        {
            if (Player.Power == Power.Freeze || GameObject.FindGameObjectsWithTag("frozen").Length == 0)
            {
                SpawnGlizzy();
                spawnTime = 0f;
            }
        }
    }

    private void SpawnGlizzy()
    {
        string name = "";
        Color color = Color.white;
        float gravity = (playTime + 20f) / 20f;
        
        int rand = Random.Range(0, 1000);
        switch (rand)
        {
            case int n when (rand >= 900):
                name = "golden";
                color = Color.yellow;
                break;
            case int n when (rand >= 850):
                name = "poison";
                color = Color.black;
                break;
            case int n when (rand >= 800):
                name = "magnet";
                color = Color.green;
                break;
            case int n when (rand >= 750):
                name = "freeze";
                color = Color.blue;
                break;
            default:
                name = "glizzy";
                color = Color.white;
                break;
        }

        GameObject instantiated = Instantiate(GlizzyPrefab, GetRandomPosition(), GlizzyPrefab.transform.rotation);
        Glizzy glizzy = instantiated.GetComponent<Glizzy>();
        glizzy.SetGravity(gravity);
        glizzy.SetColor(color);
        glizzy.Player = Player;
        glizzy.name = Player.Power == Power.Magnet ? "glizzy" : name;
    }

    private Vector3 GetRandomPosition()
    {
        float x = Random.Range(-(ScreenBounds.x * Border), ScreenBounds.x * Border);
        return new Vector3(x, ScreenBounds.y, transform.position.z);
    }

    public void Reset()
    {
        spawnTime = 0f;
        playTime = 0f;
        spawnGap = 0.5f;
    }
}
