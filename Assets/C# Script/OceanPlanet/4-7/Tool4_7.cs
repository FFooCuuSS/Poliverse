using UnityEngine;

public class Tool4_7 : MonoBehaviour
{
    private Vector3 startPos;
    private double startDsp;
    private Vector3 velocity;
    private float arriveTime;
    private float lifeTime;

    private bool grabbed;
    private Vector3 grabFrom;
    private Vector3 grabTo;
    private double grabDsp;
    private float grabDuration;

    public float Side { get; private set; }
    public double ArriveDsp => startDsp + arriveTime;

    public void Init(float side, Vector3 moveVelocity, float travelTime, float leaveTime)
    {
        startPos = transform.position;
        startDsp = AudioSettings.dspTime;
        Side = side;
        velocity = moveVelocity;
        arriveTime = travelTime;
        lifeTime = travelTime + leaveTime;
    }

    public void Grab(Vector3 target, float duration)
    {
        grabbed = true;
        grabFrom = transform.position;
        grabTo = target;
        grabDuration = Mathf.Max(0.01f, duration);
        grabDsp = AudioSettings.dspTime;
    }

    private void Update()
    {
        double now = AudioSettings.dspTime;

        if (grabbed)
        {
            float u = Mathf.Clamp01((float)(now - grabDsp) / grabDuration);
            transform.position = Vector3.Lerp(grabFrom, grabTo, u);
            if (u >= 1f) Destroy(gameObject);
            return;
        }

        float t = (float)(now - startDsp);
        transform.position = startPos + velocity * t;

        if (t >= lifeTime) Destroy(gameObject);
    }
}