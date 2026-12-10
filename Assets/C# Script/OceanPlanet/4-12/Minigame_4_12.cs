using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minigame_4_12 : MiniGameBase
{
    [Header("Test Input")]
    [SerializeField]
    private KeyCode playerInputKey = KeyCode.Space;

    [Header("Effect Objects")]
    [SerializeField]
    private ThrowEffact throwEffact;

    Queue<string> InputQueue = new Queue<string>();

    protected override float TimerDuration => 15f;

    protected override string MinigameTitle =>
        "진압 에너지 방패";

    protected override string MinigameExplain =>
        "날아오는 시위대의 물건들을 정확한 타이밍에 에너지 방패로 없애면 점수를 획득합니다.";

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
            InputQueue.Enqueue("Note");
        }

        if (action == "Input")
        {
        }
    }

    public void OnPlayerInput()
    {
        // 리듬 타이밍과 관계없이 스프라이트 모션 실행
        if (throwEffact != null)
        {
            throwEffact.Throw();
        }

        // 점수 판정 및 리듬 입력은 기존 조건을 따름
        if (IsDemoMode || IsInputLocked)
        {
            return;
        }   

        if (rhythmManager != null)
        {
            rhythmManager.ReceivePlayerInput();
        }
    }

    private void OnDisable()
    {
    }
}