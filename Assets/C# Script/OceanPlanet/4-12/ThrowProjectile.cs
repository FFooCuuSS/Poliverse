using UnityEngine;

public class ThrowProjectile : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;

    private Throw throwController;
    private Transform target;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private double startDspTime;
    private double arrivalDspTime;

    private float travelDuration;
    private float arcHeight;

    private bool isMoving;
    private bool hasReachedTarget;

    public Color ItemColor { get; private set; }

    public void Initialize(
        Throw controller,
        Transform targetTransform,
        float duration,
        float height,
        Color itemColor)
    {
        throwController = controller;
        target = targetTransform;

        travelDuration =
            Mathf.Max(0.01f, duration);

        arcHeight =
            Mathf.Max(0f, height);

        ItemColor = itemColor;

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        startPosition =
            transform.position;

        targetPosition =
            target != null
                ? target.position
                : startPosition;

        startDspTime =
            AudioSettings.dspTime;

        arrivalDspTime =
            startDspTime +
            travelDuration;

        isMoving = true;
        hasReachedTarget = false;
    }

    private void Update()
    {
        if (!isMoving ||
            hasReachedTarget)
        {
            return;
        }

        double currentDspTime =
            AudioSettings.dspTime;

        float ratio =
            Mathf.Clamp01(
                (float)(
                    (currentDspTime -
                     startDspTime) /
                    travelDuration
                )
            );

        Vector3 linearPosition =
            Vector3.Lerp(
                startPosition,
                targetPosition,
                ratio
            );

        // 4t(1-t) 포물선 공식
        float parabola =
            4f *
            ratio *
            (1f - ratio);

        transform.position =
            linearPosition +
            Vector3.up *
            arcHeight *
            parabola;

        if (currentDspTime >= arrivalDspTime)
        {
            transform.position =
                targetPosition;

            ReachTarget();
        }
    }

    private void ReachTarget()
    {
        if (hasReachedTarget)
        {
            return;
        }

        hasReachedTarget = true;
        isMoving = false;

        if (throwController != null)
        {
            throwController.NotifyThrowArrived(this);
        }

        Destroy(gameObject);
    }

    private void OnDisable()
    {
        isMoving = false;
    }
}