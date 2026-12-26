using UnityEngine;

// Initial approximation; tune against original gameplay.
public class DrinkTilt : MonoBehaviour
{
    public Transform cup;
    public Transform liquidVisual;
    [Range(0,1)] public float fill = 1f;
    public float spillRate = 0.5f;
    public float smoothing = 8f;
    public float maxTilt = 75f;
    public bool useDevice = true;
    Quaternion neutral;
    Vector3 baseScale;
    void Start()
    {
        neutral = Input.gyro.attitude;
        if (SystemInfo.supportsGyroscope) Input.gyro.enabled = true;
        if (liquidVisual) baseScale = liquidVisual.localScale;
    }
    void Update()
    {
        if (!cup) return;
        Vector3 gravity = Input.acceleration;
        float tilt = useDevice && gravity.sqrMagnitude > 0.01f
            ? Mathf.Clamp(Mathf.Atan2(gravity.x, -gravity.y) * Mathf.Rad2Deg, -maxTilt, maxTilt) : 0f;
        cup.localRotation = Quaternion.Slerp(cup.localRotation, Quaternion.Euler(0,0,-tilt), Time.deltaTime*smoothing);
        float threshold = Mathf.Lerp(65f, 12f, fill);
        float excess = Mathf.Max(0, Mathf.Abs(tilt)-threshold);
        fill = Mathf.Clamp01(fill - excess / 45f * spillRate * Time.deltaTime);
        if (liquidVisual)
        {
            liquidVisual.localScale = new Vector3(baseScale.x, baseScale.y * fill, baseScale.z);
            liquidVisual.rotation = Quaternion.identity;
        }
    }
    public void ResetFill() { fill = 1f; }
}
