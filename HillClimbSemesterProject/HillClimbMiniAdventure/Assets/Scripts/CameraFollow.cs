using UnityEngine;

/// Smoothly follows the jeep, looks ahead of it and shakes after hits.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 offset = new Vector2(3.2f, 0.9f);
    [SerializeField] private float smoothTime = 0.16f;
    [SerializeField] private float shakeFadeSpeed = 1.2f;

    private Vector3 position;
    private Vector3 velocity;
    private float shakeAmount;

    private Vector3 TargetPosition => new Vector3(target.position.x + offset.x, target.position.y + offset.y, -10f);

    public void SnapToTarget()
    {
        position = TargetPosition;
        transform.position = position;
    }

    public void Shake(float amount) => shakeAmount = Mathf.Max(shakeAmount, amount);

    private void LateUpdate()
    {
        if (Time.timeScale == 0f) return;
        position = Vector3.SmoothDamp(position, TargetPosition, ref velocity, smoothTime);
        shakeAmount = Mathf.MoveTowards(shakeAmount, 0f, shakeFadeSpeed * Time.deltaTime);
        transform.position = position + (Vector3)(Random.insideUnitCircle * shakeAmount);
    }
}
