using UnityEngine;

public class PrismRainbowProjector : MonoBehaviour
{
    [Header("References")]
    public Transform mainLight;       // Your Directional Light or Spotlight
    public Transform pyramidTransform; // The glass pyramid object

    [Header("Refraction Settings")]
    public float maxIntensity = 5f;
    public float refractionAngleOffset = 25f; // Downward bend angle of the light

    private Light rainbowLight;

    void Start()
    {
        rainbowLight = GetComponent<Light>();
    }

    void Update()
    {
        if (mainLight == null || pyramidTransform == null) return;

        // 1. Align the rainbow light with the incoming light direction, bent downward
        Vector3 incomingDir = mainLight.forward;
        Vector3 bentDir = Quaternion.AngleAxis(refractionAngleOffset, pyramidTransform.right) * incomingDir;
        transform.rotation = Quaternion.LookRotation(bentDir);

        // 2. Fade the rainbow based on whether the pyramid is facing the light
        float alignment = Vector3.Dot(-incomingDir, pyramidTransform.up);
        float intensityFactor = Mathf.Clamp01(alignment); // Strongest when light hits cleanly

        rainbowLight.intensity = intensityFactor * maxIntensity;
    }
}
