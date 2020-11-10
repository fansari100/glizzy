using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the Player's current Power.
/// </summary>
public class PowerManager : MonoBehaviour
{
    /// <summary>
    /// Represents the diffenrent Powers a Glizzy can have.
    /// </summary>
    public enum Power
    {
        Normal,
        Magnet,
        Freeze,
        Stink,
        Burn
    }

    [SerializeField] private Image PowerBorder;
    [SerializeField] private Sprite[] _borderSprites;
    [SerializeField] private float _powerDuration;
    
    private float _powerStart;

    /// <summary>
    /// Represents the Player's current Power.
    /// </summary>
    /// <value>Gets/Sets ActivePower.</value>
    public Power ActivePower {get; private set;}

    /// <summary>
    /// Starts the default Power (PowerManager.Power.Normal).
    /// </summary>
    void Start()
    {
        StartPower(PowerManager.Power.Normal);
    }

    /// <summary>
    /// Updates the status of the Player's current Power.
    /// </summary>
    void Update()
    {
        UpdatePower();
    }

    /// <summary>
    /// Updates the status of the player's current Power.
    /// </summary>
    private void UpdatePower()
    {
        if (ActivePower != Power.Normal)
        {
            _powerStart += Time.deltaTime;
            if (_powerStart >= _powerDuration)
            {
                StartPower(PowerManager.Power.Normal);
            }
        }
    }

    /// <summary>
    /// Starts the countdown for the player's new Power.
    /// </summary>
    /// <param name="power">The player's new Power.</param>
    private void StartPower(Power power)
    {
        _powerStart = 0f;
        ActivePower = power;
        SetBorder(power);
    }

    /// <summary>
    /// Sets the UI border based on the current Power.
    /// </summary>
    /// <param name="power"></param>
    private void SetBorder(Power power)
    {
        PowerBorder.sprite = _borderSprites[(int)power];
        PowerBorder.enabled = PowerBorder.sprite == null ? false : true;
    }

    /// <summary>
    /// Activates the Power from an eaten Glizzy.
    /// </summary>
    /// <param name="power">The eaten Power.</param>
    public void ActivatePower(Power power)
    {
        StartPower(power);
        ApplyType();
    }

    /// <summary>
    /// Updates the status of all Glizzies on the screen.
    /// </summary>
    private void ApplyType()
    {
        foreach (Glizzy glizzy in GameObject.FindObjectsOfType<Glizzy>())
        {
            glizzy.SwitchType(ToType(ActivePower));
        }
    }

    /// <summary>
    /// Sets the status of a Glizzy based on ActivePower.
    /// </summary>
    /// <param name="glizzy">The Glizzy to update.</param>
    public void ApplyType(Glizzy glizzy)
    {
        glizzy.SetType(ToType(ActivePower));
    }

    /// <summary>
    /// Gets the corresponding Glizzy.Type from a PowerManager.
    /// </summary>
    /// <param name="power">The PowerManager.Power.</param>
    /// <returns>A Glizzy.Type corresponding to power.</returns>
    public static Glizzy.Type ToType(Power power)
    {
        switch(power)
        {
            case Power.Magnet:
                return Glizzy.Type.Magnetic;
            case Power.Freeze:
                return Glizzy.Type.Frozen;
            case Power.Burn:
                return Glizzy.Type.Burned;
            default:
                return Glizzy.Type.Normal;
        }
    }

    /// <summary>
    /// Resets the Player's Power.
    /// </summary>
    public void Reset()
    {
        StartPower(PowerManager.Power.Normal);
    }
}
