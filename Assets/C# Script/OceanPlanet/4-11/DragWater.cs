using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DragWater : MonoBehaviour
{
    [SerializeField]
    private float minY = -4f;

    [SerializeField]
    private float maxY = 4f;

    private float fixedX;
    private float dragOffsetY;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
        fixedX = transform.position.x;
    }

    private void OnMouseDown()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(
                Input.mousePosition
            );

        dragOffsetY =
            transform.position.y -
            mousePosition.y;
    }

    private void OnMouseDrag()
    {
        if (mainCamera == null)
        {
            return;
        }

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(
                Input.mousePosition
            );

        float nextY =
            mousePosition.y +
            dragOffsetY;

        nextY =
            Mathf.Clamp(
                nextY,
                minY,
                maxY
            );

        transform.position =
            new Vector3(
                fixedX,
                nextY,
                transform.position.z
            );
    }

    private void OnTriggerEnter2D(
        Collider2D other)
    {
        Graffiti graffiti =
            other.GetComponentInParent<Graffiti>();

        if (graffiti != null)
        {
            graffiti.SetWaterOverlapping(true);
        }
    }

    private void OnTriggerExit2D(
        Collider2D other)
    {
        Graffiti graffiti =
            other.GetComponentInParent<Graffiti>();

        if (graffiti != null)
        {
            graffiti.SetWaterOverlapping(false);
        }
    }
}
