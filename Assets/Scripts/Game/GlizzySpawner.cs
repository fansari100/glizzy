using UnityEngine;

/// <summary>
/// Spawns Glizzies.
/// </summary>
public class GlizzySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] Glizzies;
    [SerializeField] private Player Player;
    [SerializeField] private GameManager GameManager;
    [SerializeField] private float _spawnWidth;
    [SerializeField] private float _spawnGap;
    [SerializeField] private float _speed;
    [SerializeField] private int _upgradeThreshold = 98;
    [SerializeField] private int _downgradeThreshold = 85;

    private float _playTime;
    private float _spawnTime;

    /// <summary>
    /// The screenbound in world values.
    /// </summary>
    /// <value>Gets/Sets ScreenBounds</value>
    public static Vector3 ScreenBounds {get; set;}

    /// <summary>
    /// Initializes the screen bounds and difficulty parameters.
    /// </summary>
    void Start()
    {
        _playTime = 0f;
        _spawnTime = 0f;
        ScreenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
    }

    /// <summary>
    /// Updates the difficulty and spawns a spawns a Glizzy.
    /// </summary>
    void Update()
    {
        UpdateDifficulty();
        if (canSpawn())
        {
            SpawnGlizzy();
            _spawnTime = 0f;
        }
    }

    /// <summary>
    /// Checks if a Glizzy can be spawned.
    /// </summary>
    /// <returns>True if can spawn a Glizzy. False if cannot.</returns>
    private bool canSpawn()
    {
        if (_spawnTime >= _spawnGap)
        {
            if (Player.PowerManager.ActivePower == PowerManager.Power.Freeze)
            {
                return true;
            }
            if (GameManager.ActiveGlizzies[Glizzy.Type.Frozen] == 0)
            {
                return true;
            }
            if (GameObject.FindGameObjectsWithTag("Glizzy").Length == 0)
            {
                GameManager.InitializeActiveGlizzies();
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Updates the difficulty (spawn rate and falling speed).
    /// </summary>
    private void UpdateDifficulty()
    {
        _playTime += Time.deltaTime;
        _spawnTime += Time.deltaTime;
        _spawnGap = Mathf.Max(0.3f, 1f - (_playTime / 120f));
        _speed = Mathf.Min(25f, 5f + _playTime / 12f);
    }

    /// <summary>
    /// Spawns a random Glizzy.
    /// </summary>
    private void SpawnGlizzy()
    {
        Glizzy glizzy = Instantiate(GetRandomGlizzy(), GetRandomPosition(), Quaternion.identity).GetComponent<Glizzy>();
        glizzy.Player = Player;
        glizzy.GameManager = GameManager;
        glizzy.Speed = Random.Range(5, _speed);
        Player.PowerManager.ApplyType(glizzy);
    }

    /// <summary>
    /// Gets a random glizzy from the pool of Glizzies.
    /// </summary>
    /// <returns>A Glizzy.</returns>
    private GameObject GetRandomGlizzy()
    {
        int index = 0;
        int rand = Random.Range(0, 100);
        int buffer = 0;
        // Don't spawn effect glizzies if magnet is active.
        if (Player.PowerManager.ActivePower == PowerManager.Power.Magnet)
        {
            buffer = 101;
        }
        switch (rand)
        {
            case int n when (rand >= _upgradeThreshold + buffer):
                index = Random.Range(2, 4);
                break;
            case int n when (rand >= _downgradeThreshold + buffer):
                index = Random.Range(4, 6);
                break;
            case int n when (rand >= 70):
                index = 1;
                break;
        }
        return Glizzies[index];
    }

    /// <summary>
    /// Returns a random position on the top of the screen to spawn.
    /// </summary>
    /// <returns>A Vector3 containing a point on the top of the screen.</returns>
    private Vector3 GetRandomPosition()
    {
        float x = Random.Range(-(ScreenBounds.x * _spawnWidth), ScreenBounds.x * _spawnWidth);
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
        _speed = 5f;
    }
}
