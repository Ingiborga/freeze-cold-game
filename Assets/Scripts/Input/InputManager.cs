using Unity.VisualScripting;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    private IInputStrategy inputStrategy;
    private static IInputStrategy currentStrategy;
    public void SetStrategy(InputType type)
    {
        currentStrategy = type switch
        {
            InputType.Keyboard => new KeyboardInput(),
            //InputType.Touch => GetComponent<TouchSliderInput>(),
            //InputType.Network => GetComponent<NetworkInput>(),
            _ => null
        };
    }
    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        SetStrategy(InputType.Touch);
#else
        SetStrategy(InputType.Keyboard);
#endif
    }

    private void Update() => currentStrategy?.UpdateInput();
}
