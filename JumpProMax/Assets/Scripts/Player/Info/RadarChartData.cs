using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;


// 添加 CreateAssetMenu 属性使其在Unity中可创建
//[CreateAssetMenu(fileName = "RadarChartData", menuName = "Radar Chart/Data")]

// 专门给雷达图用的数据类
[Serializable]
public class RadarChartData 
//public class RadarChartData : ScriptableObject
{
    public float[] values= { 6, 7, 8, 6, 7, 8 };
    public int axisCount=6;
    public float maxValue=100;

    public RadarChartData(float[] vals, float max)
    {
        values = vals;
        axisCount = vals.Length;
        maxValue = max;
    }
    public bool IsValid()
    {
        return values != null && values.Length == axisCount && maxValue > 0;
    }
    // 获取归一化后的数据
    public float[] GetNormalizedValues()
    {
        float[] normalized = new float[axisCount];
        for (int i = 0; i < axisCount; i++)
        {
            normalized[i] = Mathf.Clamp01(values[i] / maxValue);
        }
        return normalized;
    }
}
