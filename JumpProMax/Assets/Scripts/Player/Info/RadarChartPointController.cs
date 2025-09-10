using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RadarChartPointController : MonoBehaviour
{
    public RadarChart radarChart;
    //public RadarChartData radarChartData;
    public Button addPointButton;
    public Button subtractPointButton;

    void Start()
    {
        // 为按钮添加点击事件
        addPointButton.onClick.AddListener(AddPoint);
        subtractPointButton.onClick.AddListener(SubtractPoint);
    }

    // 加点方法
    void AddPoint()
    {
        for (int i = 0; i < radarChart.data.values.Length; i++)
        {
            radarChart.data.values[i] = Mathf.Min(radarChart.data.values[i] + 1, radarChart.data.maxValue);
        }
        UpdateRadarChart();
    }

    // 减点方法
    void SubtractPoint()
    {
        for (int i = 0; i < radarChart.data.values.Length; i++)
        {
            radarChart.data.values[i] = Mathf.Max(radarChart.data.values[i] - 1, 0);
        }
        UpdateRadarChart();
    }

    // 更新雷达图
    void UpdateRadarChart()
    {
        radarChart.UpdateChart(radarChart.data);
    }
}
