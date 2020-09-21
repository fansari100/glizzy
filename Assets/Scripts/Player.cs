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
        //TiltMove();
        if (Power != Power.Normal)
        {
            UpdatePower();
        }
        if (IsActive)
        {
            MouseMove();
        }
        /*
        #if UNITY_IOS
            TiltMove();
        #else
            MouseMove();
        #endif
        */

        /*
        if (Input.touchCount > 0) 
        {
            Touch touch = Input.GetTouch(0); // get first touch since touch count is greater than zero
            
            if (touch.phase == TouchPhase.Moved) 
            {
                // get the touch position from the screen touch to world point
                Vector3 touchedPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
                touchedPos.y = transform.position.y;
                // lerp and set the position of the current object to that of the touch, but smoothly over time.
                transform.position = Vector3.Lerp(transform.position, touchedPos, Time.deltaTime * Speed);

            }
        }
        */
    }

    private void UpdatePower()
    {
        _startTime += Time.deltaTime;
        if (_startTime >= _duration)
        {
            Power = Power.Normal;
            _startTime = 0;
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

    void OnTriggerEnter2D(Collider2D collider)
    {
        EatGlizzy(collider.gameObject);
    }

    private void EatGlizzy(GameObject glizzy)
    {
        switch(glizzy.name)
        {
            case "poison":
                GameManager.EndGame();
                break;
            case "magnet":
                Power = Power.Magnet;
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
