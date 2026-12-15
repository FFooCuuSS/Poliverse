using UnityEngine;

public class WaterOut : MonoBehaviour
{
    [SerializeField]
    private GameObject waterObject;

    private Renderer[] waterRenderers;

    private void Awake()
    {
        if (waterObject == null)
        {
            waterObject = gameObject;
        }

        waterRenderers =
            waterObject.GetComponentsInChildren<Renderer>(true);

        HideWater();
    }

    public void ShowWater()
    {
        SetWaterVisible(true);
    }

    public void HideWater()
    {
        SetWaterVisible(false);
    }

    private void SetWaterVisible(bool isVisible)
    {
        if (waterRenderers == null)
        {
            return;
        }

        foreach (Renderer waterRenderer in waterRenderers)
        {
            if (waterRenderer != null)
            {
                waterRenderer.enabled = isVisible;
            }
        }
    }
}
