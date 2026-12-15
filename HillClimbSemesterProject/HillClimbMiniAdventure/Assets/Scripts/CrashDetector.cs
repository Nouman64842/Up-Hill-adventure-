using UnityEngine;

/// Sits on the driver's head. Game Over when the head hits the ground or the jeep stays on its roof.
public class CrashDetector : MonoBehaviour
{
    [SerializeField] private Transform jeepBody;
    [SerializeField] private LayerMask groundLayer;
    [Tooltip("Seconds the jeep may lie upside down before Game Over.")]
    [SerializeField] private float flippedTimeLimit = 2.5f;
    [Tooltip("Falling below this height ends the run.")]
    [SerializeField] private float lowestHeight = -30f;

    private float flippedTimer;

    public bool IsFlipped => jeepBody.up.y < 0f;   // the roof points downwards

    private void OnTriggerEnter2D(Collider2D other)
    {
        bool isGround = (groundLayer.value & (1 << other.gameObject.layer)) != 0;
        if (isGround) GameManager.Instance.FailMission("The driver hit the ground!");
    }

    private void Update()
    {
        flippedTimer = IsFlipped ? flippedTimer + Time.deltaTime : 0f;
        if (flippedTimer >= flippedTimeLimit) GameManager.Instance.FailMission("The jeep flipped over!");
        if (jeepBody.position.y < lowestHeight) GameManager.Instance.FailMission("The jeep fell off the track!");
    }
}
