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
        Move(Player.Power);
        if (transform.position.y < -GlizzySpawner.ScreenBounds.y)
        {
            if (gameObject.name != "poison")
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
        switch (_power)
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
