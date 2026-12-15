using UnityEngine;

/// Background picture that moves slower than the camera and repeats forever.
[DefaultExecutionOrder(100)]   // run after the camera has moved
public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Tooltip("0 = glued to the camera (far away), 1 = moves like the ground.")]
    [SerializeField, Range(0f, 1f)] private float scrollSpeed = 0.1f;
    [SerializeField] private float verticalScroll = 0.05f;
    [SerializeField] private float height = 0f;

    public void SetSprite(Sprite sprite) => spriteRenderer.sprite = sprite;

    private void LateUpdate()
    {
        Vector3 cameraPosition = cameraTransform.position;
        float tileWidth = spriteRenderer.sprite.bounds.size.x * transform.localScale.x;
        float scroll = Mathf.Repeat(cameraPosition.x * scrollSpeed, tileWidth);
        float lift = Mathf.Clamp(cameraPosition.y * verticalScroll, -2f, 2f);
        transform.position = new Vector3(cameraPosition.x - scroll, cameraPosition.y + height - lift, 0f);
    }
}
