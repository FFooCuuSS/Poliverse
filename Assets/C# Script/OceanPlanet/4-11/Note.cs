using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Note : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField]
    private float shortOverlapTime = 1f;

    [SerializeField]
    private float longOverlapTime = 2f;

    private float moveSpeed;
    private bool isMoving;

    private void Awake()
    {
        moveSpeed =
            CalculateMoveSpeed();
    }

    private void Update()
    {
        if (!isMoving)
        {
            return;
        }

        transform.position +=
            Vector3.left *
            moveSpeed *
            Time.deltaTime;
    }

    public void StartMoving()
    {
        isMoving = true;
    }

    private float CalculateMoveSpeed()
    {
        Transform shortNote =
            FindChildByPrefix("Short");

        Transform longNote =
            FindChildByPrefix("Long");

        float shortSpeed =
            GetObjectWidth(shortNote) /
            shortOverlapTime;

        float longSpeed =
            GetObjectWidth(longNote) /
            longOverlapTime;

        if (shortNote != null &&
            longNote != null)
        {
            return (shortSpeed + longSpeed) *
                   0.5f;
        }

        if (shortNote != null)
        {
            return shortSpeed;
        }

        if (longNote != null)
        {
            return longSpeed;
        }

        return 10f;
    }

    private Transform FindChildByPrefix(
        string prefix)
    {
        Transform[] children =
            GetComponentsInChildren<Transform>(
                true
            );

        for (int i = 0;
             i < children.Length;
             i++)
        {
            Transform child =
                children[i];

            if (child == transform)
            {
                continue;
            }

            if (child.name.StartsWith(
                    prefix,
                    System.StringComparison.OrdinalIgnoreCase))
            {
                return child;
            }
        }

        return null;
    }

    private float GetObjectWidth(
        Transform target)
    {
        if (target == null)
        {
            return 0f;
        }

        Collider2D[] colliders =
            target.GetComponentsInChildren<Collider2D>(
                true
            );

        if (colliders.Length > 0)
        {
            Bounds bounds =
                colliders[0].bounds;

            for (int i = 1;
                 i < colliders.Length;
                 i++)
            {
                bounds.Encapsulate(
                    colliders[i].bounds
                );
            }

            return bounds.size.x;
        }

        SpriteRenderer[] renderers =
            target.GetComponentsInChildren<SpriteRenderer>(
                true
            );

        if (renderers.Length == 0)
        {
            return 1f;
        }

        Bounds rendererBounds =
            renderers[0].bounds;

        for (int i = 1;
             i < renderers.Length;
             i++)
        {
            rendererBounds.Encapsulate(
                renderers[i].bounds
            );
        }

        return rendererBounds.size.x;
    }
}
