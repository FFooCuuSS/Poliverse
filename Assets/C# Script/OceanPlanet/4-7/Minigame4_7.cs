using System.Collections.Generic;
using UnityEngine;

public class Minigame4_7 : MiniGameBase
{
    [Header("Tools")]
    public Tool4_7 toolLeftPrefab;
    public Tool4_7 toolRightPrefab;
    public Transform leftSpawn;

    public Transform rightSpawn;

    public Transform judgePoint;

    [Tooltip("성공하면 도구를 가져가는 곳(가운데 수리 위치)")]
    public Transform repairPoint;
    [SerializeField] private float travelTime = 1f;
    [Tooltip("판정 위치를 지난 뒤 같은 속도로 얼마나 더 가다 사라질지(초)")]
    [SerializeField] private float leaveTime = 1f;
    [SerializeField] private float grabDuration = 0.3f;

    public SpriteRenderer leftHand;
    public SpriteRenderer rightHand;
    public Sprite openHand;
    public Sprite grabHand;
    [SerializeField] private float handShowTime = 0.2f;
    [Tooltip("연타 방지 후딜레이(초)")]
    [SerializeField] private float inputDelay = 0.3f;

    [Header("Sound (Resources/SFX 안의 파일 이름)")]
    public string grabSfx;
    public string repairSfx;

    protected override float TimerDuration => 15f;
    protected override string MinigameTitle => "장비 수리";
    protected override string MinigameExplain => "도구가 수리 구역에 올 때 화면을 터치해 잡으세요.";

    private const float window = 0.4f;
    public override float hitWindowOverride => window;

    private Queue<Tool4_7> judging = new Queue<Tool4_7>();
    private float nextInputTime;

    public override void StartGame()
    {
        base.StartGame();

        judging.Clear();
        nextInputTime = 0f;
        ResetHands();
    }

    public override void OnRhythmEvent(string action)
    {
        base.OnRhythmEvent(action);

        switch (action)
        {
            case "ShowL":
                Spawn(toolLeftPrefab, leftSpawn, 1f);
                break;
            case "ShowR":
                Spawn(toolRightPrefab, rightSpawn, -1f);
                break;
        }
    }
    private void Spawn(Tool4_7 prefab, Transform from, float side)
    {
        if (prefab == null || from == null || judgePoint == null) return;

        Tool4_7 t = Instantiate(prefab, from.position, Quaternion.identity);
        Vector3 velocity = new Vector3(0f, (judgePoint.position.y - from.position.y) / travelTime, 0f);
        t.Init(side, velocity, travelTime, leaveTime);
        judging.Enqueue(t);
    }
    private void Update()
    {
        if (IsInputLocked) return;
        if (!Input.GetMouseButtonDown(0)) return;
        if (Time.time < nextInputTime) return;

        nextInputTime = Time.time + inputDelay;
       
        if (CanJudge()) OnPlayerInput();
    }

    private bool CanJudge()
    {
        if (judging.Count == 0) return false;
        return AudioSettings.dspTime >= judging.Peek().ArriveDsp - window;
    }

    private void GrabHand(float side)
    {
        SpriteRenderer h = side > 0f ? leftHand : rightHand;
        if (h == null) return;

        h.sprite = grabHand;
        CancelInvoke(nameof(ResetHands));
        Invoke(nameof(ResetHands), handShowTime);
    }

    private void ResetHands()
    {
        if (leftHand != null) leftHand.sprite = openHand;
        if (rightHand != null) rightHand.sprite = openHand;
    }
    public override void OnJudgement(JudgementResult judgement)
    {
        base.OnJudgement(judgement);

        if (judging.Count == 0) return;
        Tool4_7 t = judging.Dequeue();
        if (judgement == JudgementResult.Miss) return;

        GrabHand(t.Side);

        t.Grab(repairPoint.position, grabDuration);
        PlaySFX(grabSfx);
        Invoke(nameof(PlayRepair), grabDuration);
    }

    private void PlayRepair()
    {
        PlaySFX(repairSfx);
    }
}