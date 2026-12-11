using UnityEngine;

public class BackgroundMove : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField]
    private float moveSpeed = 2.5f;

    [Header("Loop")]
    [SerializeField]
    private float tileWidth = 10f;

    [SerializeField]
    private GameObject backgroundPrefab;

    [SerializeField]
    private int tileCount = 2;

    [SerializeField]
    private float recycleX = -15f;

    private Camera mainCamera;
    private bool isMoving;
    private bool hasCreatedNext;

    private void Awake()
    {
        mainCamera =
            Camera.main;

        if (backgroundPrefab == null)
        {
            backgroundPrefab =
                gameObject;
        }
    }

    public void StartMoving()
    {
        if (isMoving)
        {
            return;
        }

        isMoving = true;

        CreateNextBackgroundIfNeeded();
    }

    private void Update()
    {
        if (!isMoving) return;

        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (!hasCreatedNext && IsRightEdgeInsideCamera())
        {
            CreateNextBackground();
        }

        if (IsOutsideCamera())
        {
            CreateNextBackground();
            Destroy(gameObject);
        }
    }

    private bool IsRightEdgeInsideCamera()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera == null) return false;

        Bounds cam = GetCameraBounds();
        Bounds me = GetWorldBounds();

        return me.max.x < cam.max.x + 1f;
    }
    private bool IsOutsideCamera()
    {
        if (mainCamera == null)
        {
            mainCamera =
                Camera.main;
        }

        if (mainCamera == null)
        {
            return false;
        }

        Bounds cameraBounds =
            GetCameraBounds();

        Bounds backgroundBounds =
            GetWorldBounds();

        return backgroundBounds.max.x <
               cameraBounds.min.x;
    }

    private void CreateNextBackgroundIfNeeded()
    {
        BackgroundMove[] backgrounds =
            FindObjectsOfType<BackgroundMove>();

        if (backgrounds.Length <= 1)
        {
            CreateNextBackground();
        }
    }

    private void CreateNextBackground()
    {
        if (hasCreatedNext)
        {
            return;
        }

        hasCreatedNext = true;

        BackgroundMove rightmostBackground =
            FindRightmostBackground();

        Bounds currentBounds =
            GetWorldBounds();

        float backgroundWidth =
            currentBounds.size.x;

        float rightEdge;

        if (rightmostBackground == null)
        {
            rightEdge =
                currentBounds.max.x;
        }
        else
        {
            rightEdge =
                rightmostBackground
                    .GetWorldBounds()
                    .max.x;
        }

        Vector3 spawnPosition =
            transform.position;

        spawnPosition.x =
            rightEdge +
            backgroundWidth * 0.5f;

        GameObject nextObject =
            Instantiate(
                backgroundPrefab,
                spawnPosition,
                transform.rotation,
                transform.parent
            );

        BackgroundMove nextBackground =
            nextObject.GetComponent<BackgroundMove>();

        if (nextBackground != null)
        {
            nextBackground.SetMoveSpeed(
                moveSpeed
            );

            nextBackground.StartMoving();
        }
    }

    private BackgroundMove
        FindRightmostBackground()
    {
        BackgroundMove[] backgrounds =
            FindObjectsOfType<BackgroundMove>();

        BackgroundMove rightmost =
            null;

        float rightmostX =
            float.MinValue;

        for (int i = 0;
             i < backgrounds.Length;
             i++)
        {
            BackgroundMove background =
                backgrounds[i];

            if (background == this)
            {
                continue;
            }

            float maxX =
                background
                    .GetWorldBounds()
                    .max.x;

            if (maxX > rightmostX)
            {
                rightmostX =
                    maxX;

                rightmost =
                    background;
            }
        }

        return rightmost;
    }

    private Bounds GetWorldBounds()
    {
        Renderer[] renderers =
            GetComponentsInChildren<Renderer>(
                true
            );

        if (renderers.Length == 0)
        {
            return new Bounds(
                transform.position,
                Vector3.one
            );
        }

        Bounds bounds =
            renderers[0].bounds;

        for (int i = 1;
             i < renderers.Length;
             i++)
        {
            bounds.Encapsulate(
                renderers[i].bounds
            );
        }

        return bounds;
    }

    private Bounds GetCameraBounds()
    {
        float distance =
            Mathf.Abs(
                transform.position.z -
                mainCamera.transform.position.z
            );

        Vector3 bottomLeft =
            mainCamera.ViewportToWorldPoint(
                new Vector3(0f, 0f, distance)
            );

        Vector3 topRight =
            mainCamera.ViewportToWorldPoint(
                new Vector3(1f, 1f, distance)
            );

        Vector3 center =
            (bottomLeft + topRight) * 0.5f;

        Vector3 size =
            topRight - bottomLeft;

        return new Bounds(
            center,
            size
        );
    }

    private void SetMoveSpeed(
        float speed)
    {
        moveSpeed =
            speed;
    }
}