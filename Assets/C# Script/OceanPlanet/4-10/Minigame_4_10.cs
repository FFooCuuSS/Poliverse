using System.Collections;
using UnityEngine;

public class Minigame_4_10 : MiniGameBase
{
    [Header("Shrimp")]
    [SerializeField]
    private ShrimpMove[] shrimpPrefabs;

    [SerializeField]
    private Transform shrimpSpawnPoint;

    [SerializeField]
    private Transform shrimpCenterPoint;

    [SerializeField]
    private ShrimpCap shrimpCap;

    private ShrimpMove currentShrimp;

    [Header("Test Input")]
    [SerializeField]
    private KeyCode playerInputKey = KeyCode.Space;

    [SerializeField]
    private float timeToInput = 4f;

    protected override float TimerDuration =>
        15f;

    protected override string MinigameTitle =>
        "중요 새우 채집";

    protected override string MinigameExplain =>
        "새우가 정확히 가운데 오는 타이밍까지 기다렸다가 포획하면 점수를 획득합니다.";

    private void Update()
    {
        if (Input.GetKeyDown(playerInputKey))
        {
            OnPlayerInput();
        }
    }

    public override void OnRhythmEvent(string action)
    {
        action = action.Trim();

            if (action == "Show")
            {
                SpawnShrimp();
            }
    }

    private void SpawnShrimp()
    {
        if (shrimpPrefabs == null ||
            shrimpPrefabs.Length == 0 ||
            shrimpSpawnPoint == null ||
            shrimpCenterPoint == null)
        {
            Debug.LogWarning(
                "[Minigame_4_10] 새우 프리팹 또는 위치가 연결되지 않았습니다."
            );

            return;
        }

        if (currentShrimp != null)
        {
            Destroy(currentShrimp.gameObject);
        }

        int randomIndex =
            Random.Range(
                0,
                shrimpPrefabs.Length
            );

        ShrimpMove selectedShrimpPrefab =
            shrimpPrefabs[randomIndex];

        currentShrimp =
            Instantiate(
                selectedShrimpPrefab,
                shrimpSpawnPoint.position,
                shrimpSpawnPoint.rotation
            );

        currentShrimp.transform.SetParent(
            shrimpSpawnPoint.parent,
            true
        );

        currentShrimp.Initialize(
            this,
            shrimpCenterPoint,
            timeToInput
        );

        if (shrimpCap != null)
        {
            shrimpCap.Open();
        }
    }

    public override void OnPlayerInput(string action = null)
    {
        if (IsDemoMode ||
            IsInputLocked)
        {
            return;
        }

        if (currentShrimp != null)
        {
            currentShrimp.RegisterInput();
        }

        if (shrimpCap != null)
        {
            shrimpCap.StartClosing();
        }

        base.OnPlayerInput(action);
    }

    public override void OnJudgement(
        JudgementResult judgement)
    {
        if (currentShrimp == null)
        {
            return;
        }

        base.OnJudgement(judgement);

        if (judgement == JudgementResult.Perfect ||
            judgement == JudgementResult.Good)
        {
            if (shrimpCap != null)
            {
                shrimpCap.ConfirmCapture();
            }

            currentShrimp.Capture();
        }
        else if (judgement == JudgementResult.Miss)
        {
            currentShrimp.Escape();
        }
    }

    public void OnShrimpCaptured(
        ShrimpMove shrimp)
    {
        ReportManualSuccess();

        if (currentShrimp == shrimp)
        {
            currentShrimp = null;
        }
    }

    public void StartShrimpEscape(
        ShrimpMove shrimp,
        Vector3 targetLocalPosition,
        float duration,
        bool accelerate)
    {
        StartCoroutine(
            EscapeCoroutine(
                shrimp,
                targetLocalPosition,
                duration,
                accelerate
            )
        );
    }

    private IEnumerator EscapeCoroutine(
        ShrimpMove shrimp,
        Vector3 targetLocalPosition,
        float duration,
        bool accelerate)
    {
        Vector3 startPosition =
            shrimp.transform.localPosition;

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    elapsedTime / duration
                );

            float easedT = t;

            if (accelerate)
            {
                float strength =
                    Mathf.Max(1.01f, 10f);

                easedT =
                    Mathf.Log(
                        1f +
                        (strength - 1f) * t
                    ) /
                    Mathf.Log(strength);
            }

            shrimp.transform.localPosition =
                Vector3.Lerp(
                    startPosition,
                    targetLocalPosition,
                    easedT
                );

            yield return null;
        }

        shrimp.transform.localPosition =
            targetLocalPosition;

        shrimp.CompleteEscape();
    }

    public void OnShrimpEscaped(
        ShrimpMove shrimp)
    {
        ReportManualFail();
        DestroyShrimp(shrimp);
    }

    private void DestroyShrimp(
        ShrimpMove shrimp)
    {
        if (currentShrimp == shrimp)
        {
            currentShrimp = null;
        }

        Destroy(shrimp.gameObject);
    }


}
