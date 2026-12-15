using UnityEngine;

public class Minigame_4_13 : MiniGameBase
{
    [Header("Test Input")]
    [SerializeField]
    private KeyCode playerInputKey = KeyCode.Space;

    [Header("Pumps")]
    [SerializeField]
    private MachineWorking[] pumps = new MachineWorking[2];

    [Header("Player")]
    [SerializeField]
    private Player player;

    [Header("Water")]
    [SerializeField]
    private WaterOut waterOut;

    protected override float TimerDuration => 15f;

    protected override string MinigameTitle =>
        "배수 펌프";

    protected override string MinigameExplain =>
        "정확한 타이밍에 터치해 배수펌프를 내린다면 점수를 획득합니다.";

    private void Start()
    {
        if (waterOut != null)
        {
            waterOut.HideWater();
        }

        if (!HasTwoPumps())
        {
            return;
        }

        pumps[0].SetDown();
        pumps[1].SetUp();

        if (player != null)
        {
            player.SetIdle();
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(playerInputKey))
        {
            OnPlayerInput();
        }
    }

    public override void OnRhythmEvent(string action)
    {
        if (!HasTwoPumps())
        {
            return;
        }

        if (action == "Show")
        {
            pumps[0].SetDown();
            pumps[1].SetUp();

            if (player != null)
            {
                player.SetIdle();
            }

            return;
        }

        if (action == "Input")
        {
            pumps[0].SetUp();
            pumps[1].SetDown();
        }
    }

    public override void OnJudgement(JudgementResult judgement)
    {
        base.OnJudgement(judgement);

        switch (judgement)
        {
            case JudgementResult.Perfect:
            case JudgementResult.Good:
                if (player != null)
                {
                    player.SetSuccess();
                }

                if (waterOut != null)
                {
                    waterOut.ShowWater();
                }

                break;

            case JudgementResult.Miss:
                if (player != null)
                {
                    player.SetMiss();
                }

                if (waterOut != null)
                {
                    waterOut.HideWater();
                }

                break;
        }
    }

    private bool HasTwoPumps()
    {
        return pumps != null &&
               pumps.Length >= 2 &&
               pumps[0] != null &&
               pumps[1] != null;
    }

    private void OnPlayerInput()
    {
        if (IsDemoMode ||
            IsInputLocked)
        {
            return;
        }

        if (rhythmManager != null)
        {
            rhythmManager.ReceivePlayerInput();
        }
    }
}
