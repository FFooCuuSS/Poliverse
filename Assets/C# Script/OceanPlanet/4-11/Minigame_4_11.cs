using System.Collections.Generic;
using UnityEngine;

public class Minigame_4_11 : MiniGameBase
{
    [Header("Test Input")]
    [SerializeField]
    private KeyCode playerInputKey = KeyCode.Space;

    [Header("Water Effect")]
    [SerializeField]
    private GameObject waterEffectPrefab;

    [SerializeField]
    private Transform judgementLine;

    [Header("Melody")]
    [SerializeField]
    private AudioSource melodySource;

    [Header("Score")]
    [SerializeField]
    private int targetGraffitiCount;

    private GameObject waterEffectInstance;
    private readonly HashSet<Graffiti> graffitiInJudgementWindow =
        new HashSet<Graffiti>();

    private readonly HashSet<Graffiti> graffitiBeingCleaned =
        new HashSet<Graffiti>();

    private int cleanedGraffitiCount;

    protected override float TimerDuration => 15f;

    protected override string MinigameTitle =>
        "불법 낙서 세척";

    protected override string MinigameExplain =>
        "왼쪽 판정선에 물을 맞춰 그래피티를 세척하세요.";

    protected override void Awake()
    {
        base.Awake();

        if (waterEffectPrefab != null &&
            judgementLine != null)
        {
            waterEffectInstance = Instantiate(
                waterEffectPrefab,
                judgementLine.position,
                Quaternion.identity
            );

            waterEffectInstance.name =
                $"{waterEffectPrefab.name}_JudgementWater";
        }
    }

    public override void StartGame()
    {
        base.StartGame();

        cleanedGraffitiCount = 0;
        graffitiInJudgementWindow.Clear();
        graffitiBeingCleaned.Clear();

        if (targetGraffitiCount > 0)
        {
            SetRuntimeTotalNodeCount(targetGraffitiCount);
        }

        SetMelodyMuted(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(playerInputKey))
        {
            OnPlayerInput();
        }
    }

    public override void OnRhythmEvent(string action)
    {
        if (action == "Show")
        {
            return;
        }

        if (action == "Input")
        {
            OnPlayerInput();
        }
    }

    public void OnPlayerInput()
    {
        if (rhythmManager != null)
        {
            rhythmManager.ReceivePlayerInput();
        }
    }

    public void SetGraffitiState(
        Graffiti graffiti,
        bool isInJudgementWindow,
        bool isBeingCleaned)
    {
        if (graffiti == null)
        {
            return;
        }

        if (isInJudgementWindow)
        {
            graffitiInJudgementWindow.Add(graffiti);
        }
        else
        {
            graffitiInJudgementWindow.Remove(graffiti);
        }

        if (isBeingCleaned)
        {
            graffitiBeingCleaned.Add(graffiti);
        }
        else
        {
            graffitiBeingCleaned.Remove(graffiti);
        }

        bool shouldMute =
            graffitiInJudgementWindow.Count >
            graffitiBeingCleaned.Count;

        SetMelodyMuted(shouldMute);
    }

    public void RegisterGraffitiCleaned(Graffiti graffiti)
    {
        if (graffiti == null)
        {
            return;
        }

        graffitiInJudgementWindow.Remove(graffiti);
        graffitiBeingCleaned.Remove(graffiti);

        cleanedGraffitiCount++;
        ReportManualSuccess();

        SetMelodyMuted(
            graffitiInJudgementWindow.Count >
            graffitiBeingCleaned.Count
        );

        if (targetGraffitiCount > 0 &&
            cleanedGraffitiCount >= targetGraffitiCount)
        {
            Success();
        }
    }

    public void UnregisterGraffiti(Graffiti graffiti)
    {
        if (graffiti == null)
        {
            return;
        }

        graffitiInJudgementWindow.Remove(graffiti);
        graffitiBeingCleaned.Remove(graffiti);

        SetMelodyMuted(
            graffitiInJudgementWindow.Count >
            graffitiBeingCleaned.Count
        );
    }

    private void SetMelodyMuted(bool isMuted)
    {
        if (melodySource != null)
        {
            melodySource.mute = isMuted;
        }
    }
}
