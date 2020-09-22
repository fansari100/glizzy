using UnityEngine;

public class Glizzy : MonoBehaviour
{
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private Rigidbody2D Rigidbody;

    public Player Player{get; set;}
    private Power _power;

    void Start()
    {
        _power = Player.Power;
    }

    void Update()
    {
        _power = _power == Power.Magnet ? _power : Player.Power;
        name = _power == Power.Magnet ? "glizzy" : name;
        tag = _power == Power.Freeze ? "frozen" : tag;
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

    private void Move(Power power)
    {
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

    private void MoveMagnet()
    {
        float step = 25f * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, Player.transform.position, step);
    }

    private void MoveFreeze()
    {
        Rigidbody.gravityScale = 0.5f;
    }

    public void SetColor(Color color)
    {
        SpriteRenderer.color = color;
    }

    public void SetGravity(float gravity)
    {
        Rigidbody.gravityScale = gravity;
    }

    private void EndGame()
    {
        GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>().EndGame();
    }
}
