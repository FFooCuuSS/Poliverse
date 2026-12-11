using UnityEngine;

public class Minigame_4_11 : MiniGameBase
{
    [Header("Note")]
    [SerializeField]
    private Note note;

    [SerializeField]
    private BackgroundMove backgroundMove;

    [Header("Score")]
    [SerializeField]
    private int targetGraffitiCount;

    private int cleanedGraffitiCount;

    protected override float TimerDuration =>
        15f;

    protected override string MinigameTitle =>
        "불법 낙서 세척";

    protected override string MinigameExplain =>
        "오른쪽에서 다가오는 그래피티들을 수압세척기로 지우면 점수를 획득합니다.";

    protected override void Awake()
    {
        base.Awake();

        if (note == null)
        {
            note =
                FindObjectOfType<Note>();
        }

        if (backgroundMove == null)
        {
            backgroundMove =
                FindObjectOfType<BackgroundMove>();
        }
    }

    public override void StartGame()
    {
        base.StartGame();

        cleanedGraffitiCount = 0;

        if (targetGraffitiCount > 0)
        {
            SetRuntimeTotalNodeCount(
                targetGraffitiCount
            );
        }
    }

    public override void OnRhythmEvent(
        string action)
    {
        if (string.Equals(
                action,
                "Show",
                System.StringComparison.OrdinalIgnoreCase))
        {
            if (note != null)
            {
                note.StartMoving();
            }

            if (backgroundMove != null)
            {
                backgroundMove.StartMoving();
            }
        }
    }

    public void RegisterGraffitiCleaned(
        Graffiti graffiti)
    {
        if (graffiti == null)
        {
            return;
        }

        cleanedGraffitiCount++;

        ReportManualSuccess();

        if (targetGraffitiCount > 0 &&
            cleanedGraffitiCount >=
            targetGraffitiCount)
        {
            Success();
        }
    }
}
