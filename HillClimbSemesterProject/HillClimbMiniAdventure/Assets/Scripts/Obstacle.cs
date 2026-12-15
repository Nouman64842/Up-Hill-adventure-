using UnityEngine;

/// A rock or crate. A hard hit costs score, shakes the camera and plays a bump sound. Crates also break.
public class Obstacle : MonoBehaviour
{
    [SerializeField] private float hardHitSpeed = 2.5f;
    [SerializeField] private float timeBetweenHits = 1f;

    [Tooltip("Crates break into pieces, rocks stay in place.")]
    [SerializeField] private bool breakable;
    [SerializeField] private GameObject breakEffect;

    private float nextHitTime;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;
        if (Time.time < nextHitTime || collision.relativeVelocity.magnitude < hardHitSpeed) return;
        if (GameManager.Instance.State != GameManager.GameState.Playing) return;

        nextHitTime = Time.time + timeBetweenHits;
        GameManager.Instance.HitObstacle();
        AudioManager.Play(AudioManager.Sound.Bump);

        if (!breakable) return;
        Destroy(Instantiate(breakEffect, transform.position, Quaternion.identity), 1f);
        Destroy(gameObject);
    }
}
