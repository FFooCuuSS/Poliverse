using System.Collections.Generic;
using UnityEngine;

public class Minigame_4_12 : MiniGameBase
{
    [Header("Test Input")]
    [SerializeField]
    private KeyCode playerInputKey = KeyCode.Space;

    [SerializeField]
    private float shieldCooldown = 0.35f;

    [Header("Effect Objects")]
    [SerializeField]
    private ThrowEffact throwEffact;

    [SerializeField]
    private Throw throwController;

    [Header("Player Color Effect")]
    [SerializeField]
    private SpriteRenderer[] playerSpriteRenderers;

    [SerializeField]
    private float missColorFadeDuration = 0.2f;

    [SerializeField]
    private float missColorHoldDuration = 0.2f;

    private readonly Queue<string> InputQueue =
        new Queue<string>();

    private float nextInputTime;
    private Color currentPlayerColor = Color.white;
    private Color missColor = Color.white;
    private double missColorStartDspTime;
    private bool isMissColorActive;

    protected override float TimerDuration => 15f;

    protected override string MinigameTitle =>
        "진압 에너지 방패";

    protected override string MinigameExplain =>
        "날아오는 시위대의 물건들을 정확한 타이밍에 에너지 방패로 없애면 점수를 획득합니다.";

    private void Start()
    {
        if (throwController != null)
        {
            throwController.SetMissColorHandler(
                ApplyMissColor
            );
        }
    }

    private void Update()
    {
        UpdateMissColor();

        if (Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(playerInputKey))
        {
            OnPlayerInput();
        }
    }

    public override void OnRhythmEvent(string action)
    {
        if (action == "Show1")
        {
            InputQueue.Enqueue("Show1");

            if (throwController != null)
            {
                throwController.CreateThrow("Show1");
            }

            return;
        }

        if (action == "Show2")
        {
            InputQueue.Enqueue("Show2");

            if (throwController != null)
            {
                throwController.CreateThrow("Show2");
            }

            return;
        }

        if (action == "Input")
        {
            return;
        }
    }

    public override void OnJudgement(JudgementResult judgement)
    {
        base.OnJudgement(judgement);

        if (InputQueue.Count > 0)
        {
            InputQueue.Dequeue();
        }

        if (throwController != null)
        {
            throwController.ResolveNextThrow(judgement);
        }
    }

    public void OnPlayerInput()
    {
        if (IsDemoMode ||
            IsInputLocked ||
            Time.time < nextInputTime)
        {
            return;
        }

        nextInputTime =
            Time.time + shieldCooldown;

        if (throwEffact != null)
        {
            throwEffact.Throw();
        }

        if (rhythmManager != null)
        {
            rhythmManager.ReceivePlayerInput();
        }
    }

    private void ApplyMissColor(Color color)
    {
        missColor = color;
        missColorStartDspTime =
            AudioSettings.dspTime;

        isMissColorActive = true;
    }

    private void UpdateMissColor()
    {
        if (!isMissColorActive)
        {
            return;
        }

        double elapsed =
            AudioSettings.dspTime -
            missColorStartDspTime;

        float fadeDuration =
            Mathf.Max(0.01f, missColorFadeDuration);

        float holdDuration =
            Mathf.Max(0f, missColorHoldDuration);

        float totalDuration =
            fadeDuration +
            holdDuration +
            fadeDuration;

        if (elapsed >= totalDuration)
        {
            SetPlayerColor(Color.white);
            isMissColorActive = false;
            return;
        }

        float elapsedTime =
            (float)elapsed;

        if (elapsedTime < fadeDuration)
        {
            float ratio =
                elapsedTime / fadeDuration;

            SetPlayerColor(
                Color.Lerp(
                    Color.white,
                    missColor,
                    ratio
                )
            );

            return;
        }

        if (elapsedTime < fadeDuration + holdDuration)
        {
            SetPlayerColor(missColor);
            return;
        }

        float fadeOutTime =
            elapsedTime -
            fadeDuration -
            holdDuration;

        float fadeOutRatio =
            fadeOutTime / fadeDuration;

        SetPlayerColor(
            Color.Lerp(
                missColor,
                Color.white,
                fadeOutRatio
            )
        );
    }

    private void SetPlayerColor(Color color)
    {
        currentPlayerColor = color;

        if (playerSpriteRenderers == null)
        {
            return;
        }

        for (int i = 0;
             i < playerSpriteRenderers.Length;
             i++)
        {
            if (playerSpriteRenderers[i] != null)
            {
                playerSpriteRenderers[i].color =
                    currentPlayerColor;
            }
        }
    }

    private void OnDisable()
    {
        InputQueue.Clear();
        SetPlayerColor(Color.white);
        isMissColorActive = false;
    }
}