using UnityEngine;

/// <summary>
/// The glizzies the player eats.
/// </summary>
public class Glizzy : MonoBehaviour
{
    /// <summary>
    /// Represents the different types of Glizzies.
    /// </summary>
    public enum Type
    {
        Normal,
        Magnetic,
        Frozen,
    }
    
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private Rigidbody2D Rigidbody;
    [SerializeField] private Animator Animator;
    [SerializeField] private PowerManager.Power _power;
    [SerializeField] private int _score;
    [SerializeField] private int _type;
    [SerializeField] private float _speed;
    [SerializeField] private float _hungerValue;
    [SerializeField] private AudioClip _biteEffect;
    [SerializeField] private AudioClip _defaultEffect;

    /// <summary>
    /// Represents the Power gained when eating the Glizzy.
    /// </summary>
    /// <value>Get/Sets _power.</value>
    public PowerManager.Power Power
    {
        get => _power;
        private set => _power = value;
    }

    /// <summary>
    /// Represents the Glizzy's score value.
    /// </summary>
    /// <value>Gets/Sets _score.</value>
    public int Score
    {
        get => _score;
        private set => _score = value;
    }

    /// <summary>
    /// Represents the Glizzy's falling speed.
    /// </summary>
    /// <value>Gets/Sets _speed.</value>
    public float Speed
    {
        get => _speed;
        set => _speed = value;
    }

    /// <summary>
    /// Represents the Glizzy's hunger value.
    /// </summary>
    /// <value>Gets/Sets _hungerValue.</value>
    public float HungerValue
    {
        get => _hungerValue;
        set => _hungerValue = value;
    }

    /// <summary>
    /// Represents the Player.
    /// </summary>
    /// <value>Gets/Sets Player</value>
    public Player Player{get; set;}

    /// <summary>
    /// Represents the GameManager.
    /// </summary>
    /// <value>Gets/Sets GameManager.</value>
    public GameManager GameManager{get; set;}

    /// <summary>
    /// Represents the Glizzy's current Glizzy.Type.
    /// </summary>
    /// <value>Gets/Sets Status.</value>
    public Type Status{get; set;}

    /// <summary>
    /// Represents the bite sound effect.
    /// </summary>
    /// <value>Get/Sets _biteEffect.</value>
    public AudioClip SoundEffect
    {
        get => _biteEffect;
        set => _biteEffect = _defaultEffect;
    }

    /// <summary>
    /// Configures the animation and mirror of the Glizzy.
    /// </summary>
    void Start()
    {
        Animator.SetInteger("type", _type);
        if (Random.Range(0, 2) == 1)
        {
            SpriteRenderer.flipX = true;
        }
    }

    /// <summary>
    /// Moves the GLizzy and checks if it it out of bounds.
    /// </summary>
    void Update()
    {
        Move();
        if (transform.position.y < -GlizzySpawner.ScreenBounds.y)
        {
            GameManager.ActiveGlizzies[Status]--;
            Player.HungerManager.Hunger -= Mathf.Max(0f, HungerValue);
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Moves the Glizzy based on the player's power.
    /// </summary>
    private void Move()
    {
        switch (Status)
        {
            case Type.Magnetic:
                MoveMagnet();
                break;
            case Type.Frozen:
                MoveFreeze();
                break;
            default:
                MoveNormal();
                break;
        }
    }

    /// <summary>
    /// Moves the Glizzy based on the Normal power.
    /// </summary>
    private void MoveNormal()
    {
        MoveDistance(-GetDistance());
    }

    /// <summary>
    /// Moves the Glizzy based on the Magnet power.
    /// </summary>
    private void MoveMagnet()
    {
        float step = 25f * Time.deltaTime;
        Vector3 newPosition = Vector3.MoveTowards(transform.position, Player.transform.position, step);
        transform.position = new Vector3(newPosition.x, newPosition.y, transform.position.z);
    }

    /// <summary>
    /// Moves the Glizzy based on the Freeze power.
    /// </summary>
    private void MoveFreeze()
    {
        Speed = 5f;
        MoveDistance(-GetDistance() / 3f);
    }

    /// <summary>
    /// Moves the Glizzy based on the input distance.
    /// </summary>
    /// <param name="distance">The distance to move the Glizzy.</param>
    private void MoveDistance(float distance)
    {
        transform.position = new Vector3(transform.position.x, transform.position.y + distance, transform.position.z);
    }

    /// <summary>
    /// Gets the distance to move the Glizzy.
    /// </summary>
    /// <returns>A float representing Speed * time.</returns>
    private float GetDistance()
    {
        return Speed * Time.deltaTime;
    }

    /// <summary>
    /// Triggers the end game sequence.
    /// </summary>
    private void EndGame()
    {
        GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>().EndGame();
    }

    /// <summary>
    /// Switches the Glizzy's Status.
    /// </summary>
    /// <param name="type">The Glizzy.Type to switch to.</param>
    public void SwitchType(Glizzy.Type type)
    {
        GameManager.ActiveGlizzies[Status]--;
        SetType(type);
    }

    /// <summary>
    /// Sets the Glizzy's Status.
    /// </summary>
    /// <param name="type">The Glizzy.Type to set.</param>
    public void SetType(Glizzy.Type type)
    {
        Status = type;
        GameManager.ActiveGlizzies[Status]++;
        // Disable the Glizzy's effects if it is magnetized.
        if (Status == Glizzy.Type.Magnetic)
        {
            Power = PowerManager.Power.Normal;
            HungerValue = 100f;
        }
    }
}
