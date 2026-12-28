using UnityEngine;

public class Minigame4_8 : MiniGameBase
{
    [Header("Idle (대기 포즈)")]
    public Sprite opponentIdle;
    public Sprite playerIdle;

    [Header("Opponent")]
    public SpriteRenderer opponentRenderer;
    public Sprite[] opponentPoses;

    [Header("Player")]
    public SpriteRenderer playerRenderer;
    public Sprite[] playerPoses;
    public Sprite failPose;

    [Header("Timing")]
    [Tooltip("연타 방지 후딜레이(초)")]
    public float inputDelay = 0.25f;
    [Tooltip("실패 포즈 유지 시간(초)")]
    public float failDuration = 0.5f;

    [Header("Sound (Resources/SFX 안의 파일 이름)")]
    public string opponentSfx;
    public string playerSfx;

    protected override float TimerDuration => 15f;
    protected override string MinigameTitle => "댄스 배틀";
    protected override string MinigameExplain => "상대의 포즈를 보고 박자에 맞춰 화면을 터치하세요.";

    public override float hitWindowOverride => 0.4f;

    private int oppIndex;
    private int playerIndex;
    private float nextInputTime;
    private bool failing;
    private float failUntil;
    private Sprite currentPose;

    public override void StartGame()
    {
        base.StartGame();

        oppIndex = 0;
        playerIndex = 0;
        nextInputTime = 0f;
        failing = false;

        ShowIdle();
    }

    public override void OnRhythmEvent(string action)
    {
        base.OnRhythmEvent(action);

        switch (action)
        {
            case "Show":
                ShowOpponent();
                break;
            case "Reset":
                oppIndex = 0;
                playerIndex = 0;
                ShowIdle();
                break;
        }
    }

    private void Update()
    {
        if (IsInputLocked) return;

        if (Input.GetMouseButtonDown(0)) DoPose();
        if (failing && Time.time >= failUntil) EndFail();
    }

    private void ShowOpponent()
    {
        if (opponentPoses.Length == 0) return;

        opponentRenderer.sprite = opponentPoses[oppIndex % opponentPoses.Length];
        oppIndex++;
        PlaySFX(opponentSfx);
    }

    private void DoPose()
    {
        if (Time.time < nextInputTime) return;

        nextInputTime = Time.time + inputDelay;
        failing = false;

        if (playerPoses.Length > 0)
        {
            currentPose = playerPoses[playerIndex % playerPoses.Length];
            playerIndex++;
            playerRenderer.sprite = currentPose;
        }

        PlaySFX(playerSfx);
        OnPlayerInput();
    }

    public override void OnJudgement(JudgementResult judgement)
    {
        base.OnJudgement(judgement);

        if (judgement != JudgementResult.Miss) return;
        if (failPose == null) return;

        playerRenderer.sprite = failPose;
        failing = true;
        failUntil = Time.time + failDuration;
    }

    private void EndFail()
    {
        failing = false;
        playerRenderer.sprite = currentPose;
    }

    private void ShowIdle()
    {
        failing = false;
        currentPose = playerIdle;
        opponentRenderer.sprite = opponentIdle;
        playerRenderer.sprite = playerIdle;
    }
}