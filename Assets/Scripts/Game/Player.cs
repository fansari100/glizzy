using UnityEngine;

/// <summary>
/// The player.
/// </summary>
public class Player : MonoBehaviour
{
    private readonly Vector3 ShrinkFactor = new Vector3(0.9f, 0.9f, 0.9f);
    private readonly Vector3 GrowFactor = new Vector3(1.1f, 1.1f, 1.1f);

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

    public static int Combo {get; set;} = 0;

    [SerializeField] private float Speed;
    [SerializeField] private Rigidbody2D RigidBody;
    [SerializeField] private SpriteRenderer FaceRenderer;
    [SerializeField] private SpriteRenderer EyeRenderer;
    [SerializeField] private SpriteRenderer EyeBackRenderer;
    [SerializeField] private SpriteRenderer MouthRenderer;
    [SerializeField] private GameManager GameManager;
    [SerializeField] private PowerManager _powerManager;
    [SerializeField] private HungerManager _hungerManager;
    [SerializeField] private Gobbler[] Gobblers;

    private Vector3 _defaultScale;
    private int _mouthState;

    /// <summary>
    /// Sets the Player's sprite to the current Gobbler.
    /// </summary>
    void Start()
    {
        ScalePlayer();
        SetGobbler();
        Combo = 0;
    }

    /// <summary>
    /// Handles movement input.
    /// </summary>
    void Update()
    {
        if (GameManager.IsActive)
        {
            Animate();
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
        _mouthState = 1;
    }
    
    /// <summary>
    /// Updates the Player's appearance.
    /// </summary>
    private void Animate()
    {
        AnimateEat();
        AnimatePower();
    }

    /// <summary>
    /// Updates the eating animation.
    /// </summary>
    private void AnimateEat()
    {
        switch (_mouthState)
        {
            case 0:
                MouthRenderer.transform.localScale = 
                    ScaleTowards(MouthRenderer.transform.localScale, Vector3.one, GrowFactor * 3f);
                EyeRenderer.transform.localScale = 
                    ScaleTowards(EyeRenderer.transform.localScale, Vector3.one, ShrinkFactor * 3f);
                EyeBackRenderer.transform.localScale = 
                    ScaleTowards(EyeBackRenderer.transform.localScale, Vector3.one, ShrinkFactor * 3f);
                break;
            // Close mouth for 5 frames.
            case 5:
                _mouthState = 0;
                break;
            default:
                MouthRenderer.transform.localScale = 
                    ScaleTowards(MouthRenderer.transform.localScale, Vector3.one * 0.1f, ShrinkFactor / 3f);
                EyeRenderer.transform.localScale = 
                    ScaleTowards(EyeRenderer.transform.localScale, Vector3.one * 2f, GrowFactor * 3f);
                EyeBackRenderer.transform.localScale = 
                    ScaleTowards(EyeBackRenderer.transform.localScale, Vector3.one * 2f, GrowFactor * 3f);
                _mouthState++;
                break;
        }
    }

    /// <summary>
    /// Sets the Player's localScale based on the screen width.
    /// </summary>
    private void ScalePlayer()
    {
        float width = Camera.main.orthographicSize * 2f * Screen.width / Screen.height;
        transform.localScale = new Vector3(width / 9f, width / 9f, width / 9f);
        _defaultScale = transform.localScale;
    }

    /// <summary>
    /// Moves the Player based on tilt input.
    /// </summary>
    private void TiltMove()
    {
        Vector3 direction = new Vector3 (Input.acceleration.x, 0f, 0f);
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
        if (glizzy.IsActive)
        {
            Combo++;
            AudioController.PlayEffect(glizzy.SoundEffect);
            HungerManager.Hunger += glizzy.HungerValue;
            GameManager.Score += glizzy.Score;
            StatManager.EatCount++;
            if (glizzy.Power != PowerManager.Power.Normal)
            {
                StatManager.UpdateCount(glizzy.Power);
                PowerManager.ActivatePower(glizzy.Power);
            }
            glizzy.IsActive = false;
            Destroy(glizzy.gameObject);
        }
    }

    /// <summary>
    /// Resets the Player's state.
    /// </summary>
    public void Reset()
    {
        Combo = 0;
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
                EyeBackRenderer.sprite = gobbler.EyeBack;
                MouthRenderer.sprite = gobbler.Mouth;
                break;
            }
        }
    }

    /// <summary>
    /// Scales the input vector towards the target vector by the scale factor.
    /// </summary>
    /// <param name="input">The vector to scale.</param>
    /// <param name="target">The target vector to scale to.</param>
    /// <param name="scaleFactor">The scale vector to scale by.</param>
    /// <returns></returns>
    public static Vector3 ScaleTowards(Vector3 input, Vector3 target, Vector3 scaleFactor)
    {
        Vector3 scale = Vector3.Scale(input, scaleFactor);
        float scaleSize = Vector3.Magnitude(scale);
        float inputSize = Vector3.Magnitude(input);
        float targetSize = Vector3.Magnitude(target);
        if (scaleSize < inputSize)
        {
            return scaleSize < targetSize ? target : scale;
        }
        else
        {
            return scaleSize < targetSize ? scale : target;
        }
    }

    /// <summary>
    /// Returns the Player's appearance to the default state.
    /// </summary>
    private void Normal()
    {
        if (_powerManager.ActivePower != PowerManager.Power.Stink)
        {
            transform.localScale = ScaleTowards(transform.localScale, _defaultScale, GrowFactor);
        }
        if (_powerManager.ActivePower != PowerManager.Power.Burn &&
            _powerManager.ActivePower != PowerManager.Power.Stink)
        {
            FaceRenderer.color = Color.white;
            EyeRenderer.color = Color.white;
            EyeBackRenderer.color = Color.white;
            MouthRenderer.color = Color.white;
        }
    }

    /// <summary>
    /// Changes the Player's appearance to the stink state.
    /// </summary>
    private void Stink()
    {
        Vector3 target = Vector3.Scale(_defaultScale, new Vector3(0.5f, 0.5f, 0.5f));
        transform.localScale = ScaleTowards(transform.localScale, target, ShrinkFactor);
        FaceRenderer.color = Glizzy.StinkColor;
        EyeRenderer.color = Glizzy.StinkColor;
        EyeBackRenderer.color = Glizzy.StinkColor;
        MouthRenderer.color = Color.white;
    }

    /// <summary>
    /// Changes the Player's appearance to the burn state.
    /// </summary>
    private void Burn()
    {
        MouthRenderer.color = Glizzy.BurnColor;
        FaceRenderer.color = Glizzy.BurnColor;
        EyeRenderer.color = Color.white;
        EyeBackRenderer.color = Color.white;
    }

    /// <summary>
    /// Changes the Player's appearance based on the current Power.
    /// </summary>
    private void AnimatePower()
    {
        switch (_powerManager.ActivePower)
        {
            case PowerManager.Power.Stink:
                Stink();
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