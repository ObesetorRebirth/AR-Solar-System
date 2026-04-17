using UnityEngine;

/// <summary>
/// Attach this to a planet sphere. It rotates the planet continuously
/// and optionally pulses its scale for Jupiter-style effect.
/// </summary>
public class PlanetRotator : MonoBehaviour
{
    [Header("Rotation")]
    public float rotationSpeed = 30f;        // degrees per second
    public Vector3 rotationAxis = Vector3.up; // axis to rotate around

    [Header("Scale Pulse (optional - use for Jupiter)")]
    public bool enablePulse = false;
    public float pulseSpeed = 1.5f;
    public float pulseAmount = 0.05f;        // how much scale changes

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        // Continuous rotation
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);

        // Optional scale pulse
        if (enablePulse)
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            transform.localScale = originalScale * pulse;
        }
    }
}
