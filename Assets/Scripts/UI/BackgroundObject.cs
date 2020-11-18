using UnityEngine;

/// <summary>
/// Controls the movement of a floating background object.
/// </summary>
public class BackgroundObject : MonoBehaviour
{
    private const float ObjectSpeed = 0.5f;
    private const float HalfSpriteSize = 256f;

    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Sprite[] _sprites;
    private int _currentSprite;
    private Vector3 _direction;
    private float _spriteWidthOffset;
    private float _spriteHeightOffset;

    /// <summary>
    /// Configures the initial location and sprite.
    /// </summary>
    void Start()
    {
        ConfigureObject();
    }

    /// <summary>
    /// Moves the object.
    /// </summary>
    void Update()
    {
        Move(ObjectSpeed);
    }

    /// <summary>
    /// Configures a random sprite, position, and direction for the Object.
    /// </summary>
    private void ConfigureObject()
    {
        _currentSprite = GetRandomSprite();
        _spriteRenderer.sprite = _sprites[_currentSprite];
        _direction = GetRandomDirection();
        _spriteWidthOffset = _spriteRenderer.sprite.rect.width / HalfSpriteSize;
        _spriteHeightOffset = _spriteRenderer.sprite.rect.height / HalfSpriteSize;
        transform.position = GetRandomPosition();
    }

    /// <summary>
    /// Gets a random direction from 1 of the 4 intercardinal directions.
    /// </summary>
    /// <returns>A vector with x and y values of either -1f or 1f.</returns>
    private Vector3 GetRandomDirection()
    {
        float x = Random.value > 0.5f ? -1f : 1f;
        float y = Random.value > 0.5f ? -1f : 1f;
        return new Vector3(x, y, 0f);
    }

    /// <summary>
    /// Gets a random index in the class's Sprite array that is not the current index.
    /// </summary>
    /// <returns>An index in the class's Sprite array.</returns>
    private int GetRandomSprite()
    {
        return Random.Range(0, _sprites.Length);
    }

    /// <summary>
    /// Gets a random position outside of the screen's bounds.
    /// </summary>
    /// <returns>A position vector offset by the current sprite's size.</returns>
    private Vector3 GetRandomPosition()
    {
        // Whether the Object spawns from a vetical axis
        bool isVertical = Random.value > 0.5f ? true : false;
        float x;
        float y;

        if (isVertical)
        {
            x = CameraController.ScreenBounds.x * -_direction.x;
            y = Random.Range(0f, CameraController.ScreenBounds.y) * -_direction.y;
        }
        else
        {
            x = Random.Range(0f, CameraController.ScreenBounds.x) * -_direction.x;
            y = CameraController.ScreenBounds.y * -_direction.y;
        }
        x += _spriteWidthOffset * -_direction.x;
        y += _spriteHeightOffset * -_direction.y;
        
        return new Vector3(x, y, transform.position.z);
    }

    /// <summary>
    /// Moves the current Object based on the direction vector.
    /// </summary>
    /// <param name="speed">The speed to move at.</param>
    private void Move(float speed)
    {
        transform.position += new Vector3(speed * Time.deltaTime * _direction.x, speed * Time.deltaTime * _direction.y, 0f);
        if (IsOutOfBounds())
        {
            ConfigureObject();
        }
    }

    /// <summary>
    /// Checks if the Object is out of bounds.
    /// The Object is out of bounds if its sprite is past the horizontal or verticla screen bounds.
    /// </summary>
    /// <returns>True if out of bounds. False if not out of bounds.</returns>
    private bool IsOutOfBounds()
    {
        return transform.position.x < -CameraController.ScreenBounds.x - _spriteWidthOffset ||
            transform.position.x > CameraController.ScreenBounds.x + _spriteWidthOffset ||
            transform.position.y < -CameraController.ScreenBounds.y - _spriteHeightOffset ||
            transform.position.y > CameraController.ScreenBounds.y + _spriteHeightOffset;
    }
}
