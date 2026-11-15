using UnityEngine;
using UnityEngine.UI;

public class TouchSliderInput : MonoBehaviour, IInputStrategy
{
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    private float leftSignal = 0f;
    private float rightSignal = 0f;
    public void UpdateInput()
    {
        if (leftButton == null || rightButton == null || InputSignals.Instance == null) return;
        bool isLeftHeld = IsButtonHeld(leftButton);
        bool isRightHeld = IsButtonHeld(rightButton);
        leftSignal = isLeftHeld
            ? Mathf.MoveTowards(leftSignal, 1f, Time.deltaTime * 2f)
            : Mathf.MoveTowards(leftSignal, 0f, Time.deltaTime * 3f);

        rightSignal = isRightHeld
            ? Mathf.MoveTowards(rightSignal, 1f, Time.deltaTime * 2f)
            : Mathf.MoveTowards(rightSignal, 0f, Time.deltaTime * 3f);

        InputSignals.Instance.SetSignals(leftSignal, rightSignal);
    }
    private bool IsButtonHeld(Button btn)
    {
        return btn != null && btn.GetComponent<ButtonHeldDetector>()?.IsHeld == true;
    }
}
