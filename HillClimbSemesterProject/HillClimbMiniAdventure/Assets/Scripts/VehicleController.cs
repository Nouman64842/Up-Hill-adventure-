using UnityEngine;
using UnityEngine.InputSystem;

/// Drives the jeep: reads the keyboard and the on-screen pedals, then turns the wheel motors.
public class VehicleController : MonoBehaviour
{
    [Header("Input actions (Right/D, Left/A)")]
    [SerializeField] private InputActionReference accelerateAction;
    [SerializeField] private InputActionReference brakeAction;
    [SerializeField] private PedalButton gasPedal;
    [SerializeField] private PedalButton brakePedal;

    [Header("Physics parts")]
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private WheelJoint2D rearWheelJoint;
    [SerializeField] private WheelJoint2D frontWheelJoint;
    [SerializeField] private Collider2D rearWheelCollider;
    [SerializeField] private Collider2D frontWheelCollider;
    [SerializeField] private LayerMask groundLayer;

    [Header("Driving")]
    [Tooltip("Top wheel speed in degrees per second.")]
    [SerializeField] private float forwardSpeed = 1700f;
    [SerializeField] private float reverseSpeed = 700f;
    [SerializeField] private float motorTorque = 40f;
    [Tooltip("A low centre of mass keeps the jeep stable on steep hills.")]
    [SerializeField] private Vector2 centerOfMass = new Vector2(0.05f, -0.35f);

    [Header("Balancing in the air")]
    [SerializeField] private float airTorque = 55f;
    [SerializeField] private float maxSpinSpeed = 200f;

    [Header("Effects")]
    [SerializeField] private FuelSystem fuelSystem;
    [SerializeField] private AudioSource engineSound;
    [SerializeField] private ParticleSystem wheelDust;

    private bool drivingEnabled = true;

    /// 1 = accelerate, -1 = brake or reverse, 0 = no pedal.
    public float DriveInput { get; private set; }
    public float Speed => body.linearVelocity.magnitude;
    public bool IsGrounded => rearWheelCollider.IsTouchingLayers(groundLayer) || frontWheelCollider.IsTouchingLayers(groundLayer);

    private void Awake() => body.centerOfMass = centerOfMass;

    private void OnEnable()
    {
        accelerateAction.action.Enable();
        brakeAction.action.Enable();
    }

    private void OnDisable()
    {
        accelerateAction.action.Disable();
        brakeAction.action.Disable();
    }

    private void Update()
    {
        bool accelerate = accelerateAction.action.IsPressed() || gasPedal.IsPressed;
        bool brake = brakeAction.action.IsPressed() || brakePedal.IsPressed;

        DriveInput = 0f;
        if (drivingEnabled && fuelSystem.HasFuel)
            DriveInput = (accelerate ? 1f : 0f) - (brake ? 1f : 0f);

        UpdateEffects();
    }

    private void FixedUpdate()
    {
        UpdateMotors();
        if (!IsGrounded) BalanceInAir();
    }

    private void UpdateMotors()
    {
        bool useMotor = DriveInput != 0f || !drivingEnabled;   // after the run the motors hold the wheels still
        float wheelSpeed = 0f;
        if (DriveInput > 0f) wheelSpeed = forwardSpeed;
        if (DriveInput < 0f) wheelSpeed = -reverseSpeed;

        // Wheels roll to the right when they turn clockwise, which is a negative angle in Unity.
        JointMotor2D motor = new JointMotor2D { motorSpeed = -wheelSpeed, maxMotorTorque = motorTorque };
        rearWheelJoint.motor = motor;
        frontWheelJoint.motor = motor;
        rearWheelJoint.useMotor = useMotor;
        frontWheelJoint.useMotor = useMotor;
    }

    /// In the air the pedals rotate the jeep: accelerate lifts the nose, brake lowers it.
    private void BalanceInAir()
    {
        body.AddTorque(DriveInput * airTorque);
        body.angularVelocity = Mathf.Clamp(body.angularVelocity, -maxSpinSpeed, maxSpinSpeed);
    }

    private void UpdateEffects()
    {
        bool paused = Time.timeScale == 0f;
        engineSound.mute = paused || !fuelSystem.HasFuel;
        float targetPitch = 0.8f + Speed * 0.06f + Mathf.Abs(DriveInput) * 0.35f;
        engineSound.pitch = Mathf.Lerp(engineSound.pitch, targetPitch, Time.deltaTime * 5f);

        ParticleSystem.EmissionModule emission = wheelDust.emission;
        emission.enabled = DriveInput != 0f && rearWheelCollider.IsTouchingLayers(groundLayer);
    }

    public void StopDriving() => drivingEnabled = false;
}
