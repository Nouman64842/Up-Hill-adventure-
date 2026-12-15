using UnityEngine;

/// Completes the mission when the jeep drives through the finish gate.
public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) GameManager.Instance.CompleteMission();
    }
}
