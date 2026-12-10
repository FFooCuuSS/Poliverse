using UnityEngine;

public class ShrimpCap : MonoBehaviour
{
    [Header("Hand Prefabs")]
    [SerializeField]
    private Transform upperHandPrefab;

    [SerializeField]
    private Transform lowerHandPrefab;

    [Header("Open Position")]
    [SerializeField]
    private Vector3 upperHandOpenPosition =
        new Vector3(0f, 1f, 0f);

    [SerializeField]
    private Vector3 lowerHandOpenPosition =
        new Vector3(0f, -1f, 0f);

    [Header("Close Position")]
    [SerializeField]
    private Vector3 upperHandClosePosition =
        new Vector3(0f, 0.2f, 0f);

    [SerializeField]
    private Vector3 lowerHandClosePosition =
        new Vector3(0f, -0.2f, 0f);

    [SerializeField]
    private float closeDuration = 0.2f;

    private Transform upperHand;
    private Transform lowerHand;

    private double closeStartDspTime;

    private bool isClosing;
    private bool isClosed;

    private void Awake()
    {
        CreateHands();
        Open();
    }

    private void Update()
    {
        if (!isClosing)
        {
            return;
        }

        double elapsedDspTime =
            AudioSettings.dspTime -
            closeStartDspTime;

        float elapsedTime =
            Mathf.Max(
                0f,
                (float)elapsedDspTime
            );

        float t =
            Mathf.Clamp01(
                elapsedTime /
                Mathf.Max(0.01f, closeDuration)
            );

        // 처음에는 느리고 점점 빨라지는 닫힘 동작
        float easedT =
            1f - Mathf.Cos(
                t * Mathf.PI * 0.5f
            );

        MoveHands(easedT);

        if (t >= 1f)
        {
            isClosing = false;
            isClosed = true;

            MoveHands(1f);
        }
    }

    private void CreateHands()
    {
        if (upperHand == null &&
            upperHandPrefab != null)
        {
            upperHand =
                Instantiate(
                    upperHandPrefab,
                    transform
                );
        }

        if (lowerHand == null &&
            lowerHandPrefab != null)
        {
            lowerHand =
                Instantiate(
                    lowerHandPrefab,
                    transform
                );
        }
    }

    public void Open()
    {
        CreateHands();

        isClosing = false;
        isClosed = false;

        if (upperHand != null)
        {
            upperHand.localPosition =
                upperHandOpenPosition;
        }

        if (lowerHand != null)
        {
            lowerHand.localPosition =
                lowerHandOpenPosition;
        }
    }

    public void StartClosing()
    {
        if (isClosed ||
            isClosing)
        {
            return;
        }

        CreateHands();

        closeStartDspTime =
            AudioSettings.dspTime;

        isClosing = true;
    }

    public void ConfirmCapture()
    {
        CreateHands();

        if (isClosed ||
            isClosing)
        {
            return;
        }

        closeStartDspTime =
            AudioSettings.dspTime;

        isClosing = true;
    }

    public void CancelClosing()
    {
        // Miss이면 현재 위치에서 멈춤
        // 따라서 손이 완전히 닫히지 않음
        isClosing = false;
        isClosed = false;
    }

    private void MoveHands(float t)
    {
        if (upperHand != null)
        {
            upperHand.localPosition =
                Vector3.Lerp(
                    upperHandOpenPosition,
                    upperHandClosePosition,
                    t
                );
        }

        if (lowerHand != null)
        {
            lowerHand.localPosition =
                Vector3.Lerp(
                    lowerHandOpenPosition,
                    lowerHandClosePosition,
                    t
                );
        }
    }
}
