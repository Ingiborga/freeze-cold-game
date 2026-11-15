using UnityEngine;
using UnityEngine.InputSystem;


public class KeyboardInput : IInputStrategy
{
    private float left, right;
    public void UpdateInput()
    {

        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        bool isAPressed = keyboard.aKey.isPressed;
        bool isDPressed = keyboard.dKey.isPressed;

        left = isDPressed ? Mathf.MoveTowards(left, 1f, Time.deltaTime * 2f) : Mathf.MoveTowards(left, 0f, Time.deltaTime * 3f);
        right = isAPressed ? Mathf.MoveTowards(right, 1f, Time.deltaTime * 2f) : Mathf.MoveTowards(right, 0f, Time.deltaTime * 3f);
        InputSignals.Instance.SetSignals(left, right);
    }
}