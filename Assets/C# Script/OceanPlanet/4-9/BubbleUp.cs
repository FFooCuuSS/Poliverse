using UnityEngine;

public class BubbleUp : MonoBehaviour
{
    [Header("Curve")]
    [SerializeField]
    private float curveStrength = 0.35f;

    [SerializeField]
    private float curveDirection = -1f;

    [Header("Scale")]
    [SerializeField]
    [Range(0.1f, 1f)]
    private float startScaleMultiplier = 0.35f;

    private Minigame_4_9 minigame;

    private float targetLineY;
    private float destroyY;
    private float travelDuration;

    private double spawnDspTime;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private Vector3 controlPoint;
    private Vector3 lineVelocity;

    private Vector3 originalScale;
    private Vector3 startScale;

    private bool isResolved;

    public void Initialize(
        Minigame_4_9 minigame,
        float targetLineY,
        float travelDuration,
        float destroyY)
    {
        this.minigame = minigame;
        this.targetLineY = targetLineY;
        this.travelDuration = Mathf.Max(0.01f, travelDuration);
        this.destroyY = destroyY;

        startPosition = transform.position;
        targetPosition = startPosition;
        targetPosition.y = targetLineY;

        originalScale = transform.localScale;
        startScale =
            originalScale * startScaleMultiplier;

        transform.localScale = startScale;

        spawnDspTime = AudioSettings.dspTime;

        CreateBezierCurve();
    }

    private void CreateBezierCurve()
    {
        float distance =
            targetPosition.y - startPosition.y;

        Vector3 middlePoint =
            Vector3.Lerp(
                startPosition,
                targetPosition,
                0.5f
            );

        middlePoint.x +=
            Mathf.Abs(distance) *
            curveStrength *
            curveDirection;

        float endVerticalVelocity =
            distance /
            travelDuration *
            Mathf.PI *
            0.5f;

        controlPoint = middlePoint;
        controlPoint.y =
            targetPosition.y -
            endVerticalVelocity *
            travelDuration *
            0.5f;

        lineVelocity =
            2f *
            (targetPosition - controlPoint) /
            travelDuration;
    }

    private void Update()
    {
        if (isResolved)
        {
            return;
        }

        double elapsedDspTime =
            AudioSettings.dspTime - spawnDspTime;

        float elapsedTime =
            Mathf.Max(0f, (float)elapsedDspTime);

        Move(elapsedTime);

        if (transform.position.y >= destroyY)
        {
            Miss();
        }
    }

    private void Move(float elapsedTime)
    {
        if (elapsedTime < travelDuration)
        {
            float t =
                Mathf.Clamp01(
                    elapsedTime / travelDuration
                );

            transform.position =
                EvaluateQuadraticBezier(
                    t
                );

            transform.localScale =
                Vector3.Lerp(
                    startScale,
                    originalScale,
                    t
                );

            return;
        }

        float timeAfterLine =
            elapsedTime - travelDuration;

        transform.position =
            targetPosition +
            lineVelocity * timeAfterLine;

        transform.localScale =
            originalScale;
    }

    private Vector3 EvaluateQuadraticBezier(float t)
    {
        float inverseT =
            1f - t;

        return
            inverseT * inverseT * startPosition
            + 2f * inverseT * t * controlPoint
            + t * t * targetPosition;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DartProjectile dart =
            other.GetComponent<DartProjectile>();

        if (dart == null)
        {
            return;
        }

        Hit();
        dart.DestroyDart();
    }

    public void Hit()
    {
        if (isResolved)
        {
            return;
        }

        isResolved = true;
        minigame.OnBubbleHit(this);
    }

    private void Miss()
    {
        if (isResolved)
        {
            return;
        }

        isResolved = true;
        minigame.OnBubbleMiss(this);
    }
}
