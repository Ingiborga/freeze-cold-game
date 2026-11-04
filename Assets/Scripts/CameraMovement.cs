using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraMovement : MonoBehaviour
{
    public Transform levelRoot; 
    public Transform ball;
    [SerializeField] public float baseScrollSpeed = 1f;
    [SerializeField] public float maxScrollSpeed = 8f;
    [SerializeField] private float maxMove = 8f;
    public float smoothSpeed = 5f;
    private float currentScrollSpeed = 0f;
    private void OnEnable()
    {
        InputSignals.Instance.OnSignalsChanged += CameraMove;
    }
    private void OnDisable()
    {
        InputSignals.Instance.OnSignalsChanged -= CameraMove;
    }
    private void CameraMove(float left, float right)
    {
        float cleanLeft = left > 0.2f ? left : 0f;
        float cleanRight = right > 0.2f ? right : 0f;

        if (cleanLeft > 0f && cleanRight > 0f)
        {
            currentScrollSpeed = Mathf.Lerp(currentScrollSpeed, 0f, Time.deltaTime * smoothSpeed);
            return;
        }

        float maxIntensity = Mathf.Max(left, right);
        float targetSpeed = Mathf.Lerp(baseScrollSpeed, maxScrollSpeed, maxIntensity);

        currentScrollSpeed = Mathf.Lerp(currentScrollSpeed, targetSpeed, Time.deltaTime * smoothSpeed);

    }
    private void LateUpdate()
    {
        if (levelRoot == null || ball == null) return;

        levelRoot.Translate(Vector3.up * currentScrollSpeed * Time.deltaTime);

        Vector3 targetCamPos = new Vector3(transform.position.x, ball.position.y + 2f, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetCamPos, Time.deltaTime * 10f);
    }
}
