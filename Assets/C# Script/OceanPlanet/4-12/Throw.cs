using System;
using System.Collections.Generic;
using UnityEngine;

public class Throw : MonoBehaviour
{
    [Serializable]
    private class ThrowItem
    {
        public ThrowProjectile prefab;
        public float travelDuration = 1f;
        public float arcHeight = 1f;
        public Color itemColor = Color.white;
    }

    private class ThrowRecord
    {
        public ThrowProjectile projectile;
        public Color itemColor;
        public bool hasArrived;
        public bool hasJudgement;
        public MiniGameBase.JudgementResult judgement;
    }

    [Header("Throw Positions")]
    [SerializeField]
    private Transform spawnPoint;

    [SerializeField]
    private Transform playerPoint;

    [Header("Show1 - 1 Second")]
    [SerializeField]
    private ThrowItem show1Item;

    [Header("Show2 - 2 Seconds")]
    [SerializeField]
    private ThrowItem show2Item;

    private readonly Queue<ThrowRecord> throwQueue =
        new Queue<ThrowRecord>();

    private Action<Color> missColorHandler;

    public void SetMissColorHandler(
        Action<Color> handler)
    {
        missColorHandler = handler;
    }

    public void CreateThrow(string action)
    {
        ThrowItem item = null;

        if (action == "Show1")
        {
            item = show1Item;
        }
        else if (action == "Show2")
        {
            item = show2Item;
        }

        if (item == null ||
            item.prefab == null ||
            spawnPoint == null ||
            playerPoint == null)
        {
            return;
        }

        ThrowRecord record =
            new ThrowRecord
            {
                itemColor = item.itemColor
            };

        ThrowProjectile projectile =
            Instantiate(
                item.prefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

        record.projectile =
            projectile;

        projectile.Initialize(
            this,
            playerPoint,
            item.travelDuration,
            item.arcHeight,
            item.itemColor
        );

        throwQueue.Enqueue(record);
    }

    public void NotifyThrowArrived(
        ThrowProjectile projectile)
    {
        ThrowRecord record =
            FindRecord(projectile);

        if (record == null)
        {
            return;
        }

        record.hasArrived = true;

        TryCompleteFrontRecord();
    }

    public void ResolveNextThrow(
        MiniGameBase.JudgementResult judgement)
    {
        if (throwQueue.Count == 0)
        {
            return;
        }

        ThrowRecord record =
            throwQueue.Peek();

        record.hasJudgement = true;
        record.judgement = judgement;

        TryCompleteFrontRecord();
    }

    private void TryCompleteFrontRecord()
    {
        if (throwQueue.Count == 0)
        {
            return;
        }

        ThrowRecord record =
            throwQueue.Peek();

        if (!record.hasArrived ||
            !record.hasJudgement)
        {
            return;
        }

        throwQueue.Dequeue();

        if (record.judgement ==
            MiniGameBase.JudgementResult.Miss)
        {
            missColorHandler?.Invoke(
                record.itemColor
            );
        }
    }

    private ThrowRecord FindRecord(
        ThrowProjectile projectile)
    {
        foreach (ThrowRecord record in throwQueue)
        {
            if (record.projectile == projectile)
            {
                return record;
            }
        }

        return null;
    }

    private void OnDisable()
    {
        while (throwQueue.Count > 0)
        {
            ThrowRecord record =
                throwQueue.Dequeue();

            if (record.projectile != null)
            {
                Destroy(
                    record.projectile.gameObject
                );
            }
        }
    }
}
