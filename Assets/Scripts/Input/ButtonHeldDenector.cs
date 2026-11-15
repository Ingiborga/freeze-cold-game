using UnityEngine;

using UnityEngine.EventSystems;

public class ButtonHeldDetector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool IsHeld { get; private set; } = false;

    public void OnPointerDown(PointerEventData eventData) { IsHeld = true; }
    public void OnPointerUp(PointerEventData eventData) { IsHeld = false; }
}