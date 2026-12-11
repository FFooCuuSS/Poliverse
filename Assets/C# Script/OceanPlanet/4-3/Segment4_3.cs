using UnityEngine;

public class Segment4_3 : MonoBehaviour
{
    public float Width { get; private set; }
    public float PivotToLeft { get; private set; }
    public float BeltX { get; set; }
    public float BeltY { get; set; }

    public SpriteRenderer imageUp;
    public SpriteRenderer imageDown;

    public Transform[] centerPoints;


    private void Awake()
    {
        if (imageUp == null || imageDown == null) return;

        Bounds b = imageUp.bounds;
        b.Encapsulate(imageDown.bounds);

        Width = b.size.x;
        PivotToLeft = transform.position.x - b.min.x;
    }
}