using UnityEngine;

/// Burns fuel while driving and ends the run when the tank stays empty.
public class FuelSystem : MonoBehaviour
{
    [SerializeField] private VehicleController jeep;
    [Tooltip("Part of the normal fuel use that the idle engine still needs.")]
    [SerializeField, Range(0f, 1f)] private float idleUse = 0.25f;
    [Tooltip("Seconds without fuel before Game Over. A rolling jeep can still reach a fuel can.")]
    [SerializeField] private float emptyTankDelay = 3f;

    private float capacity = 100f;
    private float usePerSecond = 2f;
    private float emptyTimer;

    public float CurrentFuel { get; private set; } = 100f;
    public float FuelPercent => CurrentFuel / capacity;
    public bool HasFuel => CurrentFuel > 0f;

    public void Setup(float fuelCapacity, float fuelUsePerSecond)
    {
        capacity = fuelCapacity;
        usePerSecond = fuelUsePerSecond;
        CurrentFuel = capacity;
    }

    private void Update()
    {
        if (GameManager.Instance.State != GameManager.GameState.Playing) return;

        float load = jeep.DriveInput != 0f ? 1f : idleUse;
        CurrentFuel = Mathf.Max(0f, CurrentFuel - usePerSecond * load * Time.deltaTime);

        emptyTimer = HasFuel ? 0f : emptyTimer + Time.deltaTime;
        if (emptyTimer >= emptyTankDelay) GameManager.Instance.FailMission("You ran out of fuel!");
    }

    public void Refill(float amount) => CurrentFuel = Mathf.Min(capacity, CurrentFuel + amount);
}
