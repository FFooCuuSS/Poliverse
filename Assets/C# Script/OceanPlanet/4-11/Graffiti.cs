using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Graffiti : MonoBehaviour
{
    [Header("Cleaning")]
    [SerializeField]
    private float requiredCleaningTime = 1.5f;

    [SerializeField]
    private float judgementWindow = 0.35f;

    [Header("Judgement")]
    [SerializeField]
    private Minigame_4_11 minigame;

    [SerializeField]
    private Transform judgementLine;

    private SpriteRenderer[] spriteRenderers;
    private float cleaningTime;
    private int waterOverlapCount;
    private bool isCleaned;

    private void Awake()
    {
        spriteRenderers =
            GetComponentsInChildren<SpriteRenderer>();

        if (minigame == null)
        {
            minigame =
                FindObjectOfType<Minigame_4_11>();
        }
    }

    private void Update()
    {
        if (isCleaned)
        {
            return;
        }

        bool isInJudgementWindow =
            IsInJudgementWindow();

        bool isBeingCleaned =
            waterOverlapCount > 0;

        if (isBeingCleaned)
        {
            cleaningTime += Time.deltaTime;
            SetAlpha(0.5f);

            if (cleaningTime >= requiredCleaningTime)
            {
                Clean();
                return;
            }
        }
        else
        {
            SetAlpha(1f);
        }

        if (minigame != null)
        {
            minigame.SetGraffitiState(
                this,
                isInJudgementWindow,
                isBeingCleaned
            );
        }
    }

    public void SetWaterOverlapping(bool isOverlapping)
    {
        if (isOverlapping)
        {
            waterOverlapCount++;
        }
        else
        {
            waterOverlapCount =
                Mathf.Max(0, waterOverlapCount - 1);
        }

        if (waterOverlapCount > 0)
        {
            SetAlpha(0.5f);
        }
    }

    private bool IsInJudgementWindow()
    {
        if (judgementLine == null)
        {
            return false;
        }

        float distance =
            Mathf.Abs(
                transform.position.x -
                judgementLine.position.x
            );

        return distance <= judgementWindow;
    }

    private void Clean()
    {
        if (isCleaned)
        {
            return;
        }

        isCleaned = true;

        if (minigame != null)
        {
            minigame.RegisterGraffitiCleaned(this);
        }

        Destroy(gameObject);
    }

    private void SetAlpha(float alpha)
    {
        if (spriteRenderers == null)
        {
            return;
        }

        for (int i = 0;
             i < spriteRenderers.Length;
             i++)
        {
            SpriteRenderer spriteRenderer =
                spriteRenderers[i];

            Color color =
                spriteRenderer.color;

            color.a = alpha;
            spriteRenderer.color = color;
        }
    }

    private void OnDestroy()
    {
        if (minigame != null)
        {
            minigame.UnregisterGraffiti(this);
        }
    }
}
