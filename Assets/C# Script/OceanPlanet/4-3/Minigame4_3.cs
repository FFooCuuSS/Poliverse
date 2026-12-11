using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minigame4_3 : MiniGameBase
{
    [Header("Score")]
    [Tooltip("시작 점수, 기획서 기준으로 맞춰 주세요")]
    public int maxScore = 10;
    [Tooltip("충돌 1번당 깎이는 점수")]
    public int hitPenalty = 1;

    private int hitCount;

    [Header("Submarine")]
    public Transform submarine;
    [Tooltip("초당 상하 이동 속도. 맵 스크롤 속도와 같게 하면 45도로 진행")]
    public float verticalSpeed = 4f;

    [Header("Rotation")]
    [Tooltip("누르는 동안(상승) 돌릴 Z 각도. 떼면 0도(원래 이미지)로 돌아옴")]
    public float holdAngle = 90f;
    [Tooltip("초당 회전 속도(도). 크게 할수록 빨리 꺾임")]
    public float rotateSpeed = 360f;

    [Header("Bounds")]
    [Tooltip("화면 위아래 가장자리에서 띄울 여백 (월드 단위)")]
    [SerializeField] private float edgePadding = 0f;

    [Header("Debug")]
    [SerializeField] private bool holdLog = true;

    public Map4_3 map;

    protected override float TimerDuration => 10f;
    protected override string MinigameTitle => "웨이브 잠수함";
    protected override string MinigameExplain => "화면을 누르면 위로, 떼면 아래로 진행합니다.";
    protected override string[] AdditionalMinigameExplains => new string[]
    {
        "장애물을 피해서 오른쪽으로 계속 나아가세요."
    };

    protected override bool UseRhythmJudgementScore => false;
    protected override int ManualTotalNodeCount => maxScore;

    public bool IsHolding { get; private set; }

    private bool playing;
    private Camera cam;
    private SpriteRenderer subRenderer;

    private Collider2D subCollider;
    private ContactFilter2D filter;
    private Collider2D[] hits = new Collider2D[8];
    //private bool touching;

    [Header("Hit")]
    [Tooltip("충돌 후 무적 시간(초)")]
    public float invincibleTime = 2f;
    [Tooltip("깜빡이는 간격(초)")]
    public float blinkInterval = 0.1f;

    private float invincibleUntil;
    private bool needPlace;

    private bool followRoad;

    public override void StartGame()
    {
        base.StartGame();
        if (map != null && submarine != null) map.Begin(submarine.position.x);
        playing = true;
        SetHolding(false);

        cam = Camera.main;
        subRenderer = submarine != null ? submarine.GetComponentInChildren<SpriteRenderer>() : null;
        subCollider = submarine != null ? submarine.GetComponentInChildren<Collider2D>() : null;
        filter = new ContactFilter2D();
        filter.NoFilter();
        invincibleUntil = 0f;
        needPlace = true;

        followRoad = false;
        hitCount = 0;

        if (submarine != null)
            submarine.rotation = Quaternion.identity;
    }

    public override ScoreResult FinalizeScoreSession()
    {
        playing = false;
        SetHolding(false);

        int success = Mathf.Max(0, maxScore - hitCount * hitPenalty);
        for (int i = 0; i < success; i++) ReportManualSuccess();

        return base.FinalizeScoreSession();
    }

    private void Update()
    {
        if (!playing) return;

        if (IsInputLocked)
        {
            SetHolding(false);
            return;
        }

        SetHolding(Input.GetMouseButton(0));

        if (submarine == null) return;

        if (needPlace)
        {
            if (PlaceOnRoad()) needPlace = false;
            return;
        }

        if (Input.GetMouseButtonDown(0)) followRoad = false;
        if (Time.time >= invincibleUntil) followRoad = false;

        if (followRoad)
        {
            PlaceOnRoad();
            float roadAngle = RoadRising() ? holdAngle : 0f;
            float back = Mathf.MoveTowardsAngle(submarine.eulerAngles.z, roadAngle, rotateSpeed * Time.deltaTime);
            submarine.rotation = Quaternion.Euler(0f, 0f, back);
        }
        else
        {
            float dir = IsHolding ? 1f : -1f;
            submarine.position += Vector3.up * (dir * verticalSpeed * Time.deltaTime);

            float target = IsHolding ? holdAngle : 0f;
            float z = Mathf.MoveTowardsAngle(submarine.eulerAngles.z, target, rotateSpeed * Time.deltaTime);
            submarine.rotation = Quaternion.Euler(0f, 0f, z);

            ClampToScreen();
        }

        UpdateBlink();
        if (Time.time < invincibleUntil) return;

        Physics2D.SyncTransforms();
        if (TouchingObstacle()) OnHit();
    }

    private bool TouchingObstacle()
    {
        if (subCollider == null) return false;

        int n = subCollider.OverlapCollider(filter, hits);
        for (int i = 0; i < n; i++)
        {
            if (hits[i].CompareTag("Obstacle")) return true;
        }
        return false;
    }

    private void ClampToScreen()
    {
        if (cam == null) return;

        // 직교 카메라 기준: orthographicSize가 화면 높이의 절반(월드 단위)
        float half = subRenderer != null ? subRenderer.bounds.extents.y : 0f;

        float top = cam.transform.position.y + cam.orthographicSize - half - edgePadding;
        float bottom = cam.transform.position.y - cam.orthographicSize + half + edgePadding;

        Vector3 p = submarine.position;
        p.y = Mathf.Clamp(p.y, bottom, top);
        submarine.position = p;
    }

    private void SetHolding(bool value)
    {
        if (IsHolding == value) return;
        IsHolding = value;

        //if (holdLog)
            //Debug.Log(value ? "[4-3] 홀드 시작 (상승)" : "[4-3] 홀드 끝 (하강)");
    }

    private void OnHit()
    {
        invincibleUntil = Time.time + invincibleTime;
        Debug.Log("[4-3] 장애물 충돌");
        hitCount++;
        Debug.Log("[4-3] 충돌 " + hitCount + "회, 남은 점수 " + Mathf.Max(0, maxScore - hitCount * hitPenalty));
        followRoad = true;
        PlaceOnRoad();
    }

    private bool PlaceOnRoad()
    {
        float y;
        if (map == null || !map.GetCenterY(submarine.position.x, out y)) return false;

        Vector3 p = submarine.position;
        p.y = y;
        submarine.position = p;
        return true;
    }

    private void UpdateBlink()
    {
        if (subRenderer == null) return;

        if (Time.time < invincibleUntil) subRenderer.enabled = (int)(Time.time / blinkInterval) % 2 == 0;
        else subRenderer.enabled = true;
    }

    private bool RoadRising()
    {
        float y1;
        float y2;
        if (map == null) return false;
        if (!map.GetCenterY(submarine.position.x, out y1)) return false;
        if (!map.GetCenterY(submarine.position.x + 0.5f, out y2)) return false;
        return y2 > y1;
    }
}
