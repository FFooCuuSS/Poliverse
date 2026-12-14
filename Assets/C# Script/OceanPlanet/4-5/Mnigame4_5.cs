using System.Collections.Generic;
using UnityEngine;

public class Minigame4_5 : MiniGameBase
{
    [Header("Fish")]
    public Fish4_5 leftFish;
    public Fish4_5 rightFish;

    [Header("Tire")]
    public GameObject tire1Prefab;   // 패턴 A 타이어 (Show1)
    public GameObject tire2Prefab;   // 패턴 B 타이어 (Show2)

    [Header("Points")]
    public Transform tireStart;
    public Transform landPoint1;     // 왼쪽 복어에 닿는 곳
    public Transform landPoint2;     // 오른쪽 복어에 닿는 곳
    public Transform tireExit;       // 오른쪽으로 밀려나 사라지는 곳

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip sfxFish;
    public AudioClip sfxBounce;

    protected override float TimerDuration => 20f;
    protected override string MinigameTitle => "타이어 복어";
    protected override string MinigameExplain => "타이어가 오면 복어를 눌러 오른쪽으로 보내세요.";
    protected override string[] AdditionalMinigameExplains => new string[]
    {
        "왼쪽 복어, 오른쪽 복어 순서로 정확한 타이밍에 누르면 성공합니다."
    };

    private const float window = 0.4f;
    public override float hitWindowOverride => window;

    private readonly Queue<Tire4_5> judging = new Queue<Tire4_5>();
    private int clickFrame = -1;

    public override void StartGame()
    {
        base.StartGame();
        judging.Clear();
        clickFrame = -1;
    }

    public override void OnRhythmEvent(string action)
    {
        switch (action)
        {
            case "Show1":
                SpawnTire(tire1Prefab);
                break;

            case "Show2":
                SpawnTire(tire2Prefab);
                break;
        }
    }

    private void SpawnTire(GameObject prefab)
    {
        if (prefab == null || tireStart == null || landPoint1 == null || landPoint2 == null || tireExit == null) return;

        var go = Instantiate(prefab, tireStart.position, Quaternion.identity);
        var t = go.GetComponent<Tire4_5>();
        if (t == null) return;

        t.Init(landPoint1.position, landPoint2.position, tireExit.position);
        judging.Enqueue(t);
    }

    public void OnFishClicked(Fish4_5 fish)
    {
        if (IsInputLocked) return;
        if (clickFrame == Time.frameCount) return;
        clickFrame = Time.frameCount;

        fish.Puff();
        if (audioSource != null && sfxFish != null) audioSource.PlayOneShot(sfxFish);

        if (judging.Count == 0) return;

        // 지금 타이어가 기다리는 쪽 복어만 판정을 요청한다
        Tire4_5 t = judging.Peek();
        if (t.Failed) return;
        if (fish.isLeft != t.WaitingForLeft) return;
        if (AudioSettings.dspTime < t.NextNodeDsp - window) return;

        OnPlayerInput(fish.isLeft ? "Input" : "Tap");
    }

    public override void OnJudgement(JudgementResult judgement)
    {
        base.OnJudgement(judgement);

        if (judging.Count == 0) return;

        Tire4_5 t = judging.Peek();
        bool success = judgement != JudgementResult.Miss;
        t.Judged(success);

        if (success && audioSource != null && sfxBounce != null) audioSource.PlayOneShot(sfxBounce);
        if (t.Done) judging.Dequeue();
    }

    private void Update()
    {
        DebugRestart();
        if (!Input.GetMouseButtonDown(0)) return;

        Vector2 p = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        foreach (var c in Physics2D.OverlapPointAll(p))
        {
            var fish = c.GetComponentInParent<Fish4_5>();
            if (fish == null) continue;

            OnFishClicked(fish);
            return;
        }
    }

    // ===== 디버깅용 리스타트 (나중에 주석 처리) =====
    private void DebugRestart()
    {
        if (Input.GetKeyDown(KeyCode.R)) UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    // ============================================
}