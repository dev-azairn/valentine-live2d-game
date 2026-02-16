using UnityEngine;
using UnityEngine.UI;

public class SpecialTimeBar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public RectTransform Gauge;
    float width = 4.0f;
    float height = 0.5f;

    void Start()
    {
        UpdateUI(0);        
    }

    // Update is called once per frame
    public void UpdateUI(float gaugePercent)
    {
        Gauge.sizeDelta = new Vector2(width * gaugePercent, height);
    }

}
