using UnityEngine;

public class BalanceBar : MonoBehaviour
{
    [SerializeField] private float maxAngle = 45f;
    [SerializeField] private float smoothSpeed = 10f;
    [SerializeField] private float activationThreshold = 0.2f;
    private float targetAngle = 0f;
    private void OnEnable()
    {
        InputSignals.Instance.OnSignalsChanged += HandleSignals;
    }
    private void OnDisable()
    {
        InputSignals.Instance.OnSignalsChanged -= HandleSignals;
    }
    private void HandleSignals(float left, float right)
    {
        float cleanLeft = left > activationThreshold ? left : 0f;
        float cleanRight = right > activationThreshold ? right : 0f;
        if (cleanLeft > 0f && cleanRight > 0f)
        {
            targetAngle = 0f;
            return;
        }
        float diff = cleanRight - cleanLeft;
        targetAngle = -diff * maxAngle;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float currentZ = Mathf.LerpAngle(transform.localEulerAngles.z, targetAngle, Time.deltaTime * smoothSpeed);
        transform.localRotation = Quaternion.Euler(0, 0, currentZ);
    }
}
