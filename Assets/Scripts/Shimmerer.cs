using UnityEngine;

[RequireComponent(typeof(Light))]
public class Shimmerer : MonoBehaviour
{
    [SerializeField] private float maxIntensity = 3f;
    [SerializeField] private float pulseDuration = 0.6f;
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private float panicTime = 5f;
    [SerializeField] private float panicSpeedMultiplier = 3f;
    [SerializeField] private float panicIntensityMultiplier = 1.8f;

    private Light targetLight;
    private float elapsed;

    private void Awake()
    {
        targetLight = GetComponent<Light>();
        targetLight.intensity = maxIntensity;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        bool panicking = (lifetime - elapsed) <= panicTime;

        float speedMultiplier = panicking ? panicSpeedMultiplier : 1f;
        float intensityMultiplier = panicking ? panicIntensityMultiplier : 1f;

        float duration = pulseDuration / speedMultiplier;
        float pulse = (Mathf.Sin(elapsed / duration * Mathf.PI * 2f) + 1f) * 0.5f;

        targetLight.intensity = pulse * maxIntensity * intensityMultiplier;

        if (elapsed >= lifetime)
            Destroy(gameObject);
    }
}
