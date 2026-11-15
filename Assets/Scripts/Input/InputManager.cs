using UnityEngine;

public class InputManager : MonoBehaviour
{
    //private IInputStrategy inputStrategy;
    private IInputStrategy currentStrategy;
    public void SetStrategy(InputType type)
    {
        currentStrategy = type switch
        {
            InputType.Keyboard => new KeyboardInput(),
            InputType.Touch => GetComponent<TouchSliderInput>(),
        };
    }
    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        currentStrategy = GetComponent<TouchSliderInput>();
#else
    SetStrategy(InputType.Keyboard);
#endif
    }

    private void Update() => currentStrategy?.UpdateInput();
}
