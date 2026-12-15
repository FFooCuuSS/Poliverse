using UnityEngine;

public class MachineWorking : MonoBehaviour
{
    private const float TopPartRotationZ = -20f;

    [Header("Pump Objects")]
    [SerializeField]
    private GameObject pumpUp;

    [SerializeField]
    private GameObject pumpDown;

    [SerializeField]
    private Transform topPart;

    private Quaternion originalTopPartRotation;

    private void Awake()
    {
        FindPumpObjects();

        if (topPart != null)
        {
            originalTopPartRotation =
                topPart.localRotation;
        }

        SetUp();
    }

    public void SetDown()
    {
        SetVisualState(true);

        if (topPart != null)
        {
            topPart.localRotation =
                originalTopPartRotation *
                Quaternion.Euler(0f, 0f, TopPartRotationZ);
        }
    }

    public void SetUp()
    {
        SetVisualState(false);

        if (topPart != null)
        {
            topPart.localRotation =
                originalTopPartRotation;
        }
    }

    private void SetVisualState(bool isDown)
    {
        if (pumpUp != null)
        {
            pumpUp.SetActive(!isDown);
        }

        if (pumpDown != null)
        {
            pumpDown.SetActive(isDown);
        }
    }

    private void FindPumpObjects()
    {
        if (pumpUp == null)
        {
            pumpUp = FindChildObject("pumpup");
        }

        if (pumpDown == null)
        {
            pumpDown = FindChildObject("pumpdown");
        }

        if (topPart == null)
        {
            Transform foundTopPart =
                transform.Find("TopPart");

            if (foundTopPart != null)
            {
                topPart = foundTopPart;
            }
        }
    }

    private GameObject FindChildObject(string objectName)
    {
        Transform[] childTransforms =
            GetComponentsInChildren<Transform>(true);

        foreach (Transform child in childTransforms)
        {
            if (child.name.ToLower() ==
                objectName.ToLower())
            {
                return child.gameObject;
            }
        }

        return null;
    }
}
