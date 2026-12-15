using UnityEngine;
using UnityEngine.EventSystems;

/// On-screen driving button that works while it is held down with the mouse or a finger.
public class PedalButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private float pressedScale = 0.9f;

    public bool IsPressed { get; private set; }

    public void OnPointerDown(PointerEventData eventData) => SetPressed(true);
    public void OnPointerUp(PointerEventData eventData) => SetPressed(false);
    public void OnPointerExit(PointerEventData eventData) => SetPressed(false);
    private void OnDisable() => SetPressed(false);

    private void SetPressed(bool pressed)
    {
        IsPressed = pressed;
        transform.localScale = Vector3.one * (pressed ? pressedScale : 1f);
    }
}
