using UnityEngine;

/// <summary>
/// The player.
/// </summary>
public class Player : MonoBehaviour
{
    /// <summary>
    /// Represents the Player's PowerManager.
    /// </summary>
    /// <value>Gets/Sets _powerManager.</value>
    public PowerManager PowerManager
    {
        get => _powerManager;
        private set => _powerManager = value;
    }

    /// <summary>
    /// Represents the Player's HungerManager.
    /// </summary>
    /// <value>Gets/Sets _hungerManager.</value>
    public HungerManager HungerManager
    {
        get => _hungerManager;
        private set => _hungerManager = value;
    }

    [SerializeField] private float Speed;
    [SerializeField] private Rigidbody2D RigidBody;
    [SerializeField] private SpriteRenderer FaceRenderer;
    [SerializeField] private SpriteRenderer EyeRenderer;
    [SerializeField] private SpriteRenderer MouthRenderer;
    [SerializeField] private GameManager GameManager;
    [SerializeField] private PowerManager _powerManager;
    [SerializeField] private HungerManager _hungerManager;
    [SerializeField] private Gobbler[] Gobblers;

    /// <summary>
    /// Sets the Player's sprite to the current Gobbler.
    /// </summary>
    void Start()
    {
        SetGobbler();
    }

    /// <summary>
    /// Handles movement input.
    /// </summary>
    void Update()
    {
        if (GameManager.IsActive)
        {
            ApplyPower();
            #if UNITY_IOS || UNITY_ANDROID
                //TiltMove();
                DragMove();
            #else
                MouseMove();
            #endif
            if (transform.position.x < -CameraController.ScreenBounds.x)
            {
                transform.position = new Vector3(-CameraController.ScreenBounds.x, transform.position.y, transform.position.z);
            }
            else if (transform.position.x > CameraController.ScreenBounds.x)
            {
                transform.position = new Vector3(CameraController.ScreenBounds.x, transform.position.y, transform.position.z);
            }
        }
    }

    /// <summary>
    /// Eats the Glizzy the Player collided with.
    /// </summary>
    /// <param name="collider"></param>
    void OnTriggerEnter2D(Collider2D collider)
    {
        EatGlizzy(collider.GetComponent<Glizzy>());
    }

    /// <summary>
    /// Moves the Player based on tilt input.
    /// </summary>
    private void TiltMove()
    {
        Vector3 direction = new Vector3 (Input.acceleration.x, 0.0f, 0.0f);
        RigidBody.velocity = direction.normalized * Speed * 0.7f;
    }

    /// <summary>
    /// Moves the Player based on mouse input.
    /// </summary>
    private void MouseMove()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(mousePos.x, transform.position.y, transform.position.z);
    }

    /// <summary>
    /// Moves the Player based on touch input.
    /// </summary>
    private void DragMove()
    {
        if (Input.touchCount > 0) 
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved) 
            {
                Vector3 touchedPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
                touchedPos.y = transform.position.y;
                //transform.position = Vector3.Lerp(transform.position, touchedPos, Time.deltaTime * Speed * 1.5f);
                transform.position = touchedPos;
            }
        }
    }

    /// <summary>
    /// Eats a Glizzy and applies its effects.
    /// </summary>
    /// <param name="glizzy">The Glizzy eaten.</param>
    private void EatGlizzy(Glizzy glizzy)
    {
        AudioController.PlayEffect(glizzy.SoundEffect);
        HungerManager.Hunger += glizzy.HungerValue;
        GameManager.Score += glizzy.Score;
        if (glizzy.Power != PowerManager.Power.Normal)
        {
            PowerManager.ActivatePower(glizzy.Power);
        }
        GameManager.ActiveGlizzies[glizzy.Status]--;
        Destroy(glizzy.gameObject);
    }

    /// <summary>
    /// Resets the Player's state.
    /// </summary>
    public void Reset()
    {
        PowerManager.Reset();
        HungerManager.Reset();
    }

    /// <summary>
    /// Sets the Player's sprite to the current Gobbler.
    /// </summary>
    private void SetGobbler()
    {
        foreach (Gobbler gobbler in Gobblers)
        {
            if (gobbler.Name == StatManager.CurrentGobbler)
            {
                FaceRenderer.sprite = gobbler.Face;
                EyeRenderer.sprite = gobbler.Eye;
                MouthRenderer.sprite = gobbler.Mouth;
                break;
            }
        }
    }

    /// <summary>
    /// Shrinks the Player's size.
    /// </summary>
    private void Shrink()
    {
        transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
    }

    /// <summary>
    /// Grows the Player's size.
    /// </summary>
    private void Normal()
    {
        if (_powerManager.ActivePower != PowerManager.Power.Stink)
        {
            transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
        }
        if (_powerManager.ActivePower != PowerManager.Power.Burn)
        {
            FaceRenderer.color = Color.white;
        }
    }

    /// <summary>
    /// Sets the Player's face SpriteRenderer to black.
    /// </summary>
    private void Burn()
    {
        FaceRenderer.color = Color.black;
    }

    /// <summary>
    /// Applies the active power to the Player.
    /// </summary>
    private void ApplyPower()
    {
        switch (_powerManager.ActivePower)
        {
            case PowerManager.Power.Stink:
                Shrink();
                goto default;
            case PowerManager.Power.Burn:
                Burn();
                goto default;
            default:
                Normal();
                break;
        }
    }
}