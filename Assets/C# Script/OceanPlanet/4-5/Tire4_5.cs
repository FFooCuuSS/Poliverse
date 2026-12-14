using UnityEngine;

public class Tire4_5 : MonoBehaviour
{
    [Header("타이밍")]
    [Tooltip("등장(Show)부터 왼쪽 복어에 닿기까지(초)")]
    public float approachTime = 0.5f;
    [Tooltip("왼쪽 복어에서 오른쪽 복어에 닿기까지(초). Input과 Tap 사이 간격")]
    public float fishInterval = 1f;
    [Tooltip("오른쪽 복어에서 밀려나 사라지기까지(초)")]
    public float exitTime = 0.8f;

    [Header("튕김 모양")]
    [Tooltip("꼭짓점이 목표 위치보다 얼마나 높은지")]
    public float apexHeight = 1.5f;
    [Tooltip("튕김 시간 중 내려오는 데 쓰는 비율")]
    [Range(0.1f, 0.9f)] public float fallRatio = 0.5f;
    [Tooltip("떨어지는 타이어를 지우는 깊이")]
    public float killDepth = 12f;

    [Header("회전")]
    public float spinSpeed = 0f;

    private int judgeCount;
    private bool failed;
    private bool pushPending;

    private Vector3 land1;
    private Vector3 land2;
    private Vector3 exitPos;
    private double firstNodeDsp;
    private int hopIndex;

    private Vector3 from;
    private Vector3 to;
    private double hopStart;
    private float hopDuration;
    private float apexY;
    private float fallSpeed;

    public bool WaitingForLeft => judgeCount == 0;
    public bool Failed => failed;
    public bool Done => judgeCount >= 2;
    public double NextNodeDsp => firstNodeDsp + (judgeCount == 0 ? 0f : fishInterval);

    public void Init(Vector3 landPos1, Vector3 landPos2, Vector3 exit)
    {
        land1 = landPos1;
        land2 = landPos2;
        exitPos = exit;
        firstNodeDsp = AudioSettings.dspTime + approachTime;
        hopIndex = 0;
        StartHop(transform.position, land1, approachTime);
    }

    public void Judged(bool success)
    {
        judgeCount++;
        if (!success) failed = true;
        else if (!failed) pushPending = true;
    }

    private void StartHop(Vector3 start, Vector3 target, float duration)
    {
        from = start;
        to = target;
        hopDuration = Mathf.Max(0.1f, duration);
        hopStart = AudioSettings.dspTime;
        apexY = Mathf.Max(from.y, to.y) + apexHeight;
        fallSpeed = (apexY - to.y) / (hopDuration * fallRatio);
    }

    private void Update()
    {
        double now = AudioSettings.dspTime;
        float t = (float)(now - hopStart);

        transform.position = PosAt(t);
        transform.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);

        if (hopIndex == 2 && t >= hopDuration) { Destroy(gameObject); return; }
        if (transform.position.y < land1.y - killDepth) { Destroy(gameObject); return; }

        // 복어에 닿은 뒤 밀어 올릴 판정이 있으면, 지금 위치에서 다음 튕김을 시작
        if (pushPending && t >= hopDuration) Launch(now);
    }

    private void Launch(double now)
    {
        pushPending = false;
        hopIndex++;

        if (hopIndex == 1) StartHop(transform.position, land2, (float)(firstNodeDsp + fishInterval - now));
        else StartHop(transform.position, exitPos, exitTime);
    }

    // 올라갈 때는 빠르게 시작해서 점점 느려지고, 내려올 때는 일정한 속도.
    // 목표를 지나서도 같은 속도로 계속 떨어진다.
    private Vector3 PosAt(float t)
    {
        float fallTime = hopDuration * fallRatio;
        float riseTime = hopDuration - fallTime;

        Vector3 p = to;
        p.x = Mathf.LerpUnclamped(from.x, to.x, t / hopDuration);

        if (t < riseTime)
        {
            float u = t / riseTime;
            p.y = Mathf.Lerp(from.y, apexY, 1f - (1f - u) * (1f - u));
        }
        else
        {
            p.y = apexY - fallSpeed * (t - riseTime);
        }
        return p;
    }
}