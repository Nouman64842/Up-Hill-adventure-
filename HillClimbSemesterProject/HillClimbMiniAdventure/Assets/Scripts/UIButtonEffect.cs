using UnityEngine;
using UnityEngine.EventSystems;

/// Makes a button grow on hover, shrink on press and play the click sound.
public class UIButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.06f;
    [SerializeField] private float pressedScale = 0.94f;
    [SerializeField] private float speed = 14f;

    private float targetScale = 1f;

    public void OnPointerEnter(PointerEventData eventData) => targetScale = hoverScale;
    public void OnPointerExit(PointerEventData eventData) => targetScale = 1f;
    public void OnPointerUp(PointerEventData eventData) => targetScale = hoverScale;

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = pressedScale;
        AudioManager.Play(AudioManager.Sound.Click);
    }

    private void OnDisable()
    {
        targetScale = 1f;
        transform.localScale = Vector3.one;
    }

    // Unscaled time keeps the buttons alive in the pause menu.
    private void Update() =>
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * targetScale, speed * Time.unscaledDeltaTime);
}
