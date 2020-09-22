using UnityEngine;

/// <summary>
/// The player.
/// </summary>
public class Player : MonoBehaviour
{
    [SerializeField] private float Speed;
    [SerializeField] private Rigidbody2D RigidBody;
    [SerializeField] private GameManager GameManager;

    /// <summary>
    /// Represents whether the player can move.
    /// </summary>
    /// <value>Gets/Sets IsActive.</value>
    public bool IsActive {get; set;}
    /// <summary>
    /// Represents the player's current power.
    /// </summary>
    /// <value>Gets/Sets Power.</value>
    public Power Power {get; set;}

    private float _powerStart;
    private float _powerDuration;

    void Start()
    {
        Power = Power.Normal;
        IsActive = true;
        _powerDuration = 5f;
    }

    void Update()
    {
        if (Power != Power.Normal)
        {
            UpdatePower();
        }
        if (IsActive)
        {
            MouseMove();
            //TiltMove();
            //DragMove();
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        EatGlizzy(collider.gameObject);
    }

    /// <summary>
    /// Starts the countdown for the player's new Power.
    /// </summary>
    /// <param name="power">The player's new Power.</param>
    private void StartPower(Power power)
    {
        _powerStart = 0f;
        Power = power;
    }

    /// <summary>
    /// Updates the status of the player's Power.
    /// </summary>
    private void UpdatePower()
    {
        _powerStart += Time.deltaTime;
        // Reset if duration has passed
        if (_powerStart >= _powerDuration)
        {
            Power = Power.Normal;
        }
    }

    /// <summary>
    /// Moves the Player based on tilt input.
    /// </summary>
    private void TiltMove()
    {
        Vector3 direction = new Vector3 (Input.acceleration.x, 0.0f, 0.0f);
        RigidBody.velocity = direction.normalized * Speed;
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
                transform.position = Vector3.Lerp(transform.position, touchedPos, Time.deltaTime * Speed);

            }
        }
    }

    /// <summary>
    /// Eats a glizzy calculates effects.
    /// </summary>
    /// <param name="glizzy">The Glizzy eaten.</param>
    private void EatGlizzy(GameObject glizzy)
    {
        switch(glizzy.name)
        {
            case "poison":
                GameManager.EndGame();
                break;
            case "magnet":
                StartPower(Power.Magnet);
                goto default;
            case "freeze":
                StartPower(Power.Freeze);
                goto default;
            default:
                GameManager.Score += glizzy.name == "golden" ? 5 : 1;
                Destroy(glizzy);
                break;
        }
    }

    /// <summary>
    /// Resets the player's state.
    /// </summary>
    public void Reset()
    {
        StartPower(Power.Normal);
        IsActive = true;
    }
}
