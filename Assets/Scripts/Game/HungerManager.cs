using UnityEngine;
using UnityEngine.UI;

public class HungerManager : MonoBehaviour
{
    private const int HungerScale = 1000;
    [SerializeField] private Image HungerBar;
    [SerializeField] private GameManager GameManager;
    [SerializeField] private float _drainRate;
    [SerializeField] private float _freezeDrainRate;
    [SerializeField] private float _drainTime;
    private float _currentDrainRate;
    private float _time;

    /// <summary>
    /// Represent's the Player's hunger.
    /// </summary>
    /// <value>Gets/Sets HungerBar.fillAmount.</value>
    public float Hunger
    {
        get => HungerBar.fillAmount * HungerScale;
        set => HungerBar.fillAmount = value / HungerScale;
    }

    /// <summary>
    /// Represent's the rate at which the Player's hunger drains.
    /// </summary>
    /// <value>Gets/Sets _currentDrainRate.</value>
    public float DrainRate
    {
        get => _currentDrainRate;
        set => _currentDrainRate = value;
    }

    /// <summary>
    /// Sets the initial DrainRate.
    /// </summary>
    void Start()
    {
        ResetDrainRate();
    }

    /// <summary>
    /// Calculates the Player's hunger and checks if it is empty.
    /// </summary>
    void Update()
    {
        if (GameManager.ActiveGlizzies[Glizzy.Type.Frozen] > 0 || GameManager.ActiveGlizzies[Glizzy.Type.Magnetic] > 0)
        {
            FreezeDrainRate();
        }
        else
        {
            ResetDrainRate();
        }

        if (GameManager.IsActive)
        {
            DrainHunger();
            if (Hunger <= 0f)
            {
                GameManager.EndGame();
            }
        }
    }

    /// <summary>
    /// Decreases the Player's hunger.
    /// </summary>
    private void DrainHunger()
    {
        _time += Time.deltaTime;
        if (_time >= _drainTime)
        {
            Hunger -= DrainRate;
            _time = 0f;
        }
    }

    /// <summary>
    /// Sets the DrainRate to a frozen rate when a Power is gained.
    /// </summary>
    public void FreezeDrainRate()
    {
        DrainRate = _freezeDrainRate;
    }

    /// <summary>
    /// Sets the DrainRate to its default value.
    /// </summary>
    public void ResetDrainRate()
    {
        DrainRate = _drainRate;
    }

    /// <summary>
    /// Resets the Hunger and DrainRate.
    /// </summary>
    public void Reset()
    {
        Hunger = HungerScale * 1f;
        ResetDrainRate();
    }
}
