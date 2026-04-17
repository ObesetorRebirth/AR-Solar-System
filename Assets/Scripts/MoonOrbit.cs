using UnityEngine;

/// <summary>
/// Attach this to a small sphere child of Mars to make it orbit.
/// The moon orbits around its parent planet.
/// </summary>
public class MoonOrbit : MonoBehaviour
{
    [Header("Orbit Settings")]
    public float orbitRadius = 0.12f;   // distance from planet center
    public float orbitSpeed = 90f;      // degrees per second
    public float orbitHeight = 0f;      // vertical offset

    private float currentAngle = 0f;

    void Update()
    {
        currentAngle += orbitSpeed * Time.deltaTime;
        float rad = currentAngle * Mathf.Deg2Rad;

        // Calculate position relative to parent
        float x = Mathf.Cos(rad) * orbitRadius;
        float z = Mathf.Sin(rad) * orbitRadius;

        transform.localPosition = new Vector3(x, orbitHeight, z);
    }
}
