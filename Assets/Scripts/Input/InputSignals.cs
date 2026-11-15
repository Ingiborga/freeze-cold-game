using System;
using UnityEngine;
using UnityEngine.UI;

public class InputSignals : MonoBehaviour
{
    public static InputSignals Instance { get; private set; }
    public float LeftSignal {  get; private set; }
    public float RightSignal { get; private set; }
    public event Action<float, float> OnSignalsChanged;
    //проверка на существование других экземпляров
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;    }
    public void SetSignals(float left,float right)
    {
        LeftSignal = Mathf.Clamp01(left);
        RightSignal = Mathf.Clamp01(right);
        OnSignalsChanged?.Invoke(LeftSignal, RightSignal);
    }
}
