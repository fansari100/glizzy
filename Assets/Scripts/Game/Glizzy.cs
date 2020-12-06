using UnityEngine;
using System.Collections;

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
        Stinky,
        Burned
    }
    
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private Rigidbody2D Rigidbody;
    [SerializeField] private Animator Animator;
    [SerializeField] private CapsuleCollider2D Collider;
    [SerializeField] private CapsuleCollider2D Hitbox;
    [SerializeField] private PowerManager.Power _power;
    [SerializeField] private int _score;
    [SerializeField] private int _type;
    [SerializeField] private float _speed;
    [SerializeField] private float _hungerValue;
    [SerializeField] private AudioClip _biteEffect;
    [SerializeField] private AudioClip _defaultEffect;
    [SerializeField] private AudioClip _bounceEffect;

    private static readonly Color32 _stinkColor = new Color32(97, 149, 80, 255);
    private static readonly Color32 _burnColor = new Color32(0, 0, 0, 255);
    private static readonly Color32 _freezeColor = Color.white;
    private static readonly Color32 _ironColor = new Color32();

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
    /// Represents whether the Glizzy is active.
    /// </summary>
    /// <value>Gets/Sets IsActive</value>
    public bool IsActive {get; set;} = true;

    /// <summary>
    /// Represents the color for the stink power.
    /// </summary>
    /// <returns>Gets _stinkColor.</returns>
    public static Color32 StinkColor => _stinkColor;

    /// <summary>
    /// Represents the color for the burn power.
    /// </summary>
    /// <returns>Gets _burnColor.</returns>
    public static Color32 BurnColor => _burnColor;

    /// <summary>
    /// Represents the color for the magnet power.
    /// </summary>
    /// <returns>Gets _ironColor.</returns>
    public static Color32 IronColor => _ironColor;

    /// <summary>
    /// Represents the color for the freeze power.
    /// </summary>
    /// <returns>Gets _freezeColor.</returns>
    public static Color32 FreezeColor => _freezeColor;

    /// <summary>
    /// Configures the animation and mirror of the Glizzy.
    /// </summary>
    void Awake()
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
        if (IsActive)
        {
            ApplyEffect();
        }
        if (transform.position.y < -GlizzySpawner.ScreenBounds.y)
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        GameManager.ActiveGlizzies[Status]--;
    }

    /// <summary>
    /// Bounces and disables the Glizzy.
    /// </summary>
    /// <param name="collision">The physics collision.</param>
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Barrier" && IsActive)
        {
            Bounce();
            Hitbox.enabled = false;
            Collider.enabled = false;
            IsActive = false;
            StartCoroutine(Fade(SpriteRenderer.color, Color.clear, 1f));
            Player.HungerManager.Hunger -= Mathf.Max(0f, Mathf.Min(HungerValue, 50) * 3f);
            if (Power != PowerManager.Power.Burn && 
                Power != PowerManager.Power.Stink)
            {
                StatManager.BestCombo = Mathf.Max(StatManager.BestCombo, Player.Combo);
                Player.Combo = 0;
            }
        }
    }
    
    /// <summary>
    /// Updates the Glizzy's properties based on its Power.
    /// </summary>
    private void ApplyEffect()
    {
        switch (Status)
        {
            case Type.Magnetic:
                SoundEffect = null;
                MoveMagnet();
                break;
            case Type.Frozen:
                Animator.SetFloat("speed", 0.3f);
                MoveFreeze();
                break;
            case Type.Burned:
                HungerValue = Mathf.Min(25f, HungerValue);
                goto default;
            default:
                Animator.SetFloat("speed", 2f);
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

    /// <summary>
    /// Applies a bounce force to the Glizzy.
    /// </summary>
    private void Bounce()
    {
        Rigidbody.gravityScale = 1f;
        Rigidbody.AddForce(Vector2.up * 10f);
        Rigidbody.AddTorque(Random.Range(0, 2) == 1 ? -50f : 50f);
        AudioController.PlayEffect(_bounceEffect);
    }

    /// <summary>
    /// Fades the Glizzy's color over a duration.
    /// </summary>
    /// <param name="start">The starting color.</param>
    /// <param name="end">The target color.</param>
    /// <param name="duration">The fade duration.</param>
    /// <returns>An IEnumerator.</returns>
    IEnumerator Fade(Color start, Color end, float duration) {
        for (float t = 0f; t < duration; t += Time.deltaTime) {
            float normalizedTime = t / duration;
            SpriteRenderer.color = Color.Lerp(start, end, normalizedTime);
            yield return null;
        }
        SpriteRenderer.color = end;
    }
}
