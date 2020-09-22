using UnityEngine;

/// <summary>
/// Spawns Glizzies.
/// </summary>
public class GlizzySpawner : MonoBehaviour
{
    [SerializeField] private GameObject GlizzyPrefab;
    [SerializeField] private Player Player;
    [SerializeField] private float Border;

    /// <summary>
    /// The screenbound in world values.
    /// </summary>
    /// <value>Gets/Sets ScreenBounds</value>
    public static Vector3 ScreenBounds {get; set;}

    private float _spawnTime = 0f;
    private float _playTime = 0f;
    private float _spawnGap = 0.5f;
    private float _gravity = 1f;

    void Start()
    {
        ScreenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
    }

    void Update()
    {
        UpdateDifficulty();
        if (_spawnTime >= _spawnGap)
        {
            // We don't want to spawn Glizzies while there are still frozen ones dropping.
            if (Player.Power == Power.Freeze || GameObject.FindGameObjectsWithTag("frozen").Length == 0)
            {
                SpawnGlizzy();
                _spawnTime = 0f;
            }
        }
    }

    /// <summary>
    /// Updates the difficulty (spawn rate and falling speed).
    /// </summary>
    private void UpdateDifficulty()
    {
        _playTime += Time.deltaTime;
        _spawnTime += Time.deltaTime;
        _spawnGap = 0.5f - (_playTime / 300f);
        _gravity = (_playTime + 20f) / 20f;
    }

    /// <summary>
    /// Spawns a random Glizzy.
    /// </summary>
    private void SpawnGlizzy()
    {
        string name = "";
        Color color = Color.white;
        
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
        glizzy.SetGravity(_gravity);
        glizzy.SetColor(color);
        glizzy.Player = Player;
        glizzy.name = Player.Power == Power.Magnet ? "glizzy" : name;
    }

    /// <summary>
    /// Returns a random position on the top of the screen to spawn.
    /// </summary>
    /// <returns>A Vector3 containing a point on the top of the screen.</returns>
    private Vector3 GetRandomPosition()
    {
        float x = Random.Range(-(ScreenBounds.x * Border), ScreenBounds.x * Border);
        return new Vector3(x, ScreenBounds.y, transform.position.z);
    }

    /// <summary>
    /// Resets the difficulty values.
    /// </summary>
    public void Reset()
    {
        _spawnTime = 0f;
        _playTime = 0f;
        _spawnGap = 0.5f;
        _gravity = 1f;
    }
}
