using UnityEngine;

public class Graffiti : MonoBehaviour
{
    [Header("Cleaning")]
    [SerializeField]
    private float requiredCleaningTime = 0.8f;

    [Header("Score")]
    [SerializeField]
    private Minigame_4_11 minigame;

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

        if (waterOverlapCount > 0)
        {
            cleaningTime +=
                Time.deltaTime;

            SetAlpha(0.5f);

            if (cleaningTime >=
                requiredCleaningTime)
            {
                Clean();
            }

            return;
        }

        SetAlpha(1f);
    }

    public void SetWaterOverlapping(
        bool isOverlapping)
    {
        if (isOverlapping)
        {
            waterOverlapCount++;
        }
        else
        {
            waterOverlapCount =
                Mathf.Max(
                    0,
                    waterOverlapCount - 1
                );
        }

        if (waterOverlapCount > 0)
        {
            SetAlpha(0.5f);
        }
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
            minigame.RegisterGraffitiCleaned(
                this
            );
        }

        Destroy(gameObject);
    }

    private void SetAlpha(
        float alpha)
    {
        if (spriteRenderers == null)
        {
            return;
        }

        for (int i = 0;
             i < spriteRenderers.Length;
             i++)
        {
            Color color =
                spriteRenderers[i].color;

            color.a = alpha;

            spriteRenderers[i].color =
                color;
        }
    }
}
