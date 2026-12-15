using UnityEngine;
using UnityEngine.UI;

public class SuspicionUI : MonoBehaviour
{
    public SuspicionData suspicionData;
    public Image fillImage;
    public float maxSuspicion = 50f;

    void Update()
    {
        if (suspicionData != null && fillImage != null)
        {
            // 0 = empty, 1 = full
            fillImage.fillAmount = (float)suspicionData.suspicionMeter / maxSuspicion;
        }
    }
}