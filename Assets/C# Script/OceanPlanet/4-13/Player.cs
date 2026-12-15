using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Player Sprite")]
    [SerializeField]
    private SpriteRenderer spriteRenderer;

    [SerializeField]
    private Sprite idleSprite;

    [SerializeField]
    private Sprite successSprite;

    [SerializeField]
    private Sprite missSprite;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        SetIdle();
    }

    public void SetIdle()
    {
        SetSprite(idleSprite);
    }

    public void SetSuccess()
    {
        SetSprite(successSprite);
    }

    public void SetMiss()
    {
        SetSprite(missSprite);
    }

    private void SetSprite(Sprite sprite)
    {
        if (spriteRenderer != null &&
            sprite != null)
        {
            spriteRenderer.sprite = sprite;
        }
    }
}