using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;

public class ButtonHeldDetector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool IsHeld { get; private set; } = false;

    public void OnPointerDown(PointerEventData eventData) {
        transform.DOScale(1.1f, 0.1f).SetLoops(2, LoopType.Yoyo);
        IsHeld = true; }
    public void OnPointerUp(PointerEventData eventData) { IsHeld = false; }
}