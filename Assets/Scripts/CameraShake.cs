using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake instance;

    private void Awake()
    {
        instance = this;
    }

    private float shakeTimer;
    private float shakeIntensity;
    private Vector3 originalPos;

    void Start()
    {
        originalPos = transform.localPosition;
    }

    public void Shake(float intensity, float duration)
    {
        shakeIntensity = intensity;
        shakeTimer = duration;
    }

    void Update()
    {
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;
            transform.localPosition = originalPos + Random.insideUnitSphere * shakeIntensity;
            
            if (shakeTimer <= 0)
            {
                transform.localPosition = originalPos;
            }
        }
    }
}
