using UnityEngine;

public class SpaceShake : MonoBehaviour
{
    [Header("Shake")]
    public float shakeAmount = 0.12f;
    public float shakeSpeed = 2.5f;
    public bool shakeX = true, shakeY = true;

    private Vector3 originalPos;

    void Start()
    {
        originalPos = transform.localPosition;
    }

    void LateUpdate()
    {
        float offsetX = shakeX ? Mathf.Sin(Time.time * shakeSpeed) * shakeAmount : 0f;
        float offsetY = shakeY ? Mathf.Cos(Time.time * shakeSpeed * 1.3f) * shakeAmount : 0f;
        transform.localPosition = originalPos + new Vector3(offsetX, offsetY, 0f);
    }
}