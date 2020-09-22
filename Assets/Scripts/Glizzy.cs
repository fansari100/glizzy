using UnityEngine;

/// <summary>
/// The glizzies the player eats.
/// </summary>
public class Glizzy : MonoBehaviour
{
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private Rigidbody2D Rigidbody;

    /// <summary>
    /// Represents the Player.
    /// </summary>
    /// <value>Gets/Sets Player</value>
    public Player Player{get; set;}
    
    private Power _power;

    void Start()
    {
        _power = Player.Power;
    }

    void Update()
    {
        UpdateState();
        Move(_power);
        if (transform.position.y < -GlizzySpawner.ScreenBounds.y)
        {
            if (SpriteRenderer.color == Color.white || SpriteRenderer.color == Color.yellow)
            {
                EndGame();
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    /// <summary>
    /// Updates the status of the Glizzy.
    /// </summary>
    private void UpdateState()
    {
        _power = _power == Power.Magnet ? _power : Player.Power;
        name = _power == Power.Magnet ? "glizzy" : name;
        tag = _power == Power.Freeze ? "frozen" : tag;
    }

    /// <summary>
    /// Moves the Glizzy based on the player's power.
    /// </summary>
    /// <param name="power">The player's Power enum.</param>
    private void Move(Power power)
    {
        // Sets the poweer if a power was obtained while it is on screen.
        if (_power == Power.Normal)
        {
            _power = power;
        }
        switch (power)
        {
            case Power.Magnet:
                MoveMagnet();
                break;
            case Power.Freeze:
                MoveFreeze();
                break;
        }
    }

    /// <summary>
    /// Moves the Glizzy based on the Magnet power.
    /// </summary>
    private void MoveMagnet()
    {
        float step = 25f * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, Player.transform.position, step);
    }

    /// <summary>
    /// Moves the Glizzy based on the Freeze power.
    /// </summary>
    private void MoveFreeze()
    {
        Rigidbody.gravityScale = 0.5f;
    }

    /// <summary>
    /// Sets the SpriteRenderer color of the Glizzy.
    /// </summary>
    /// <param name="color">The color to set.</param>
    public void SetColor(Color color)
    {
        SpriteRenderer.color = color;
    }

    /// <summary>
    /// Setss the Rigidbody gravityScale of the Glizzy.
    /// </summary>
    /// <param name="gravity">The gravity value to set.</param>
    public void SetGravity(float gravity)
    {
        Rigidbody.gravityScale = gravity;
    }

    /// <summary>
    /// Triggers the end game sequence.
    /// </summary>
    private void EndGame()
    {
        GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>().EndGame();
    }
}
