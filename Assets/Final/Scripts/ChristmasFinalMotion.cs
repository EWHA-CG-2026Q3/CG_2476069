using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ChristmasOrbitTrain : MonoBehaviour
{
    public Transform center;
    public float radius = 2.35f;
    public float height = .12f;
    public float turnsPerMinute = 4f;
    private float angle;
    private void Update()
    {
        if (center == null) return;
        angle += turnsPerMinute * 6f * Time.deltaTime;
        float a = angle * Mathf.Deg2Rad;
        transform.position = center.position + new Vector3(Mathf.Cos(a) * radius, height, Mathf.Sin(a) * radius);
        transform.rotation = Quaternion.LookRotation(new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)), Vector3.up);
    }
}

/// <summary>Optional camera tour. Press Space to start; Escape pauses. Paths are editable in the Inspector.</summary>
public sealed class ChristmasCameraTour : MonoBehaviour
{
    public Transform[] waypoints;
    [Min(.1f)] public float secondsPerLeg = 4f;
    public bool playOnStart;
    private int targetIndex;
    private bool playing;
    private float legTime;
    private Vector3 legStart;
    private Quaternion rotationStart;
    private void Start() { playing = playOnStart; legStart = transform.position; rotationStart = transform.rotation; }
    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame && waypoints != null && waypoints.Length > 1) { playing = true; targetIndex = 0; legTime = 0; legStart = transform.position; rotationStart = transform.rotation; }
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) playing = false;
        if (!playing || waypoints == null || waypoints.Length == 0) return;
        Transform target = waypoints[targetIndex]; if (target == null) return;
        legTime += Time.deltaTime; float t = Mathf.Clamp01(legTime / secondsPerLeg); t = t * t * (3f - 2f * t);
        transform.position = Vector3.Lerp(legStart, target.position, t);
        transform.rotation = Quaternion.Slerp(rotationStart, target.rotation, t);
        if (legTime >= secondsPerLeg) { targetIndex = (targetIndex + 1) % waypoints.Length; legTime = 0; legStart = transform.position; rotationStart = transform.rotation; }
    }
}
