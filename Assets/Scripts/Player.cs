using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float Speed;
    [SerializeField] private Rigidbody2D RigidBody;
    [SerializeField] private GameManager GameManager;

    public bool IsActive {get; set;}
    public bool IsMagnetic {get; set;}
    public Power Power {get; set;}

    private float _startTime;
    private float _duration;

    void Start()
    {
        Power = Power.Normal;
        IsActive = true;
        _duration = 5f;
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

    private void SetPower(Power power)
    {
        _startTime = 0f;
        Power = power;
    }

    private void UpdatePower()
    {
        _startTime += Time.deltaTime;
        if (_startTime >= _duration)
        {
            Power = Power.Normal;
        }
    }

    private void TiltMove()
    {
        Vector3 direction = new Vector3 (Input.acceleration.x, 0.0f, 0.0f);
        RigidBody.velocity = direction.normalized * Speed;
    }

    private void MouseMove()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(mousePos.x, transform.position.y, transform.position.z);
    }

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

    private void EatGlizzy(GameObject glizzy)
    {
        switch(glizzy.name)
        {
            case "poison":
                GameManager.EndGame();
                break;
            case "magnet":
                SetPower(Power.Magnet);
                goto default;
            case "freeze":
                SetPower(Power.Freeze);
                goto default;
            default:
                GameManager.Score += glizzy.name == "golden" ? 5 : 1;
                Destroy(glizzy);
                break;
        }
    }

    public void Reset()
    {
        Power = Power.Normal;
        IsActive = true;
    }
}
