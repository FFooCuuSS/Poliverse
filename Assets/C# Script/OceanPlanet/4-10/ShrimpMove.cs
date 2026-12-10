using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShrimpMove : MonoBehaviour
{
    [Header("Input Timing")]
    [SerializeField]
    private float escapeDistance = 10f;

    [SerializeField]
    private float inputMissEscapeDuration = 0.4f;

    private Minigame_4_10 minigame;

    private Vector3 startLocalPosition;
    private Vector3 targetLocalPosition;
    private Vector3 movementDirection;

    private double spawnDspTime;
    private double inputDspTime;

    private float movementSpeed;

    private bool isMoving;  
    private bool isResolved;
    private bool hasReceivedInput;
    private bool hasPassedGoal;

    public void Initialize(
        Minigame_4_10 minigame,
        Transform targetPoint,
        float timeToInput)
    {
        this.minigame = minigame;

        startLocalPosition =
            transform.localPosition;

        if (targetPoint.parent == transform.parent)
        {
            targetLocalPosition =
                targetPoint.localPosition;
        }
        else
        {
            targetLocalPosition =
                transform.parent.InverseTransformPoint(
                    targetPoint.position
                );
        }

        Vector3 travelVector =
            targetLocalPosition -
            startLocalPosition;

        float travelDistance =
            travelVector.magnitude;

        movementDirection =
            travelDistance > 0.0001f
                ? travelVector.normalized
                : Vector3.right;

        movementSpeed =
            travelDistance /
            Mathf.Max(0.01f, timeToInput);

        spawnDspTime =
            AudioSettings.dspTime;

        hasReceivedInput = false;
        hasPassedGoal = false;
        isMoving = true;
        isResolved = false;
    }

    private void Update()
    {
        if (!isMoving ||
            isResolved)
        {
            return;
        }

        float elapsedTime =
            Mathf.Max(
                0f,
                (float)(
                    AudioSettings.dspTime -
                    spawnDspTime
                )
            );

        transform.localPosition =
            startLocalPosition +
            movementDirection *
            movementSpeed *
            elapsedTime;

        float distanceFromStart =
            Vector3.Dot(
                transform.localPosition -
                startLocalPosition,
                movementDirection
            );

        float distanceToGoal =
            Vector3.Dot(
                targetLocalPosition -
                startLocalPosition,
                movementDirection
            );

        hasPassedGoal =
            distanceFromStart >= distanceToGoal;
    }

    public void RegisterInput()
    {
        if (isResolved ||
            hasReceivedInput)
        {
            return;
        }

        hasReceivedInput = true;
        inputDspTime =
            AudioSettings.dspTime;
    }

    public void Capture()
    {
        if (isResolved)
        {
            return;
        }

        isResolved = true;
        isMoving = false;

        // 잡힌 새우는 삭제하지 않고 현재 위치에 남김
        minigame.OnShrimpCaptured(this);
    }

    public void Escape()
    {
        if (isResolved)
        {
            return;
        }

        isResolved = true;
        isMoving = false;

        if (!hasReceivedInput)
        {
            EscapeAfterAutoMiss();
            return;
        }

        Vector3 escapeDirection =
            hasPassedGoal
                ? movementDirection
                : -movementDirection;

        Vector3 escapeTarget =
            transform.localPosition +
            escapeDirection *
            escapeDistance;

        minigame.StartShrimpEscape(
            this,
            escapeTarget,
            inputMissEscapeDuration,
            true
        );
    }

    private void EscapeAfterAutoMiss()
    {
        // Auto Miss는 기존 속도와 방향을 그대로 유지
        Vector3 escapeTarget =
            transform.localPosition +
            movementDirection *
            escapeDistance;

        float escapeDuration =
            escapeDistance /
            Mathf.Max(0.01f, movementSpeed);

        minigame.StartShrimpEscape(
            this,
            escapeTarget,
            escapeDuration,
            false
        );
    }

    public void CompleteEscape()
    {
        minigame.OnShrimpEscaped(this);
    }
}
