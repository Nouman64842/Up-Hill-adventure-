using UnityEngine;

/// A coin or fuel can. Used by both the Coin and the FuelCan prefab.
public class Collectible : MonoBehaviour
{
    public enum ItemType { Coin, Fuel }

    [SerializeField] private ItemType type;
    [SerializeField] private GameObject collectEffect;

    private bool collected;

    public ItemType Type => type;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // The jeep has several colliders, so make sure the item is only counted once.
        if (collected || !other.CompareTag("Player")) return;
        if (GameManager.Instance.State != GameManager.GameState.Playing) return;
        collected = true;

        if (type == ItemType.Coin)
        {
            GameManager.Instance.CollectCoin();
            AudioManager.Play(AudioManager.Sound.Coin);
        }
        else
        {
            GameManager.Instance.CollectFuel();
            AudioManager.Play(AudioManager.Sound.Fuel);
        }

        Destroy(Instantiate(collectEffect, transform.position, Quaternion.identity), 1f);
        Destroy(gameObject);
    }
}
