using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RadarChart))]
//[ExecuteInEditMode]
public class RadarChartLabels : MonoBehaviour
{
    [Header("标签设置")]
    public string[] labels = new string[] { "攻击", "防御", "体力", "速度", "技巧", "意志" };
    public Font labelFont;
    public int fontSize = 14;
    public Color labelColor = Color.white;
    [Range(0.1f, 2f)] public float labelOffset = 1.2f;
    public bool showLabelBackground = true;
    public Color backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.7f);
    [Range(0f, 20f)] public float backgroundPadding = 5f;

    private RadarChart radarChart;
    private RectTransform rectTransform;
    private List<GameObject> labelObjects = new List<GameObject>();

    void Start()
    {
        radarChart = GetComponent<RadarChart>();
        rectTransform = GetComponent<RectTransform>();

        // 初始创建标签
        CreateLabels();
    }

    void Update()
    {
        // 当雷达图数据变化时更新标签位置
        if (radarChart != null && radarChart.data != null &&
            labelObjects.Count == radarChart.data.axisCount)
        {
            UpdateLabelPositions();
        }
        else if (radarChart != null && radarChart.data != null &&
                 labelObjects.Count != radarChart.data.axisCount)
        {
            // 如果轴数变化，重建标签
            DestroyLabels();
            CreateLabels();
        }
    }

    private void CreateLabels()
    {
        if (radarChart == null || radarChart.data == null ||
            labels == null || labels.Length != radarChart.data.axisCount)
        {
            Debug.LogWarning("无法创建标签：数据不匹配或未初始化");
            return;
        }

        for (int i = 0; i < radarChart.data.axisCount; i++)
        {
            string labelText = (i < labels.Length) ? labels[i] : $"轴 {i + 1}";
            GameObject labelObj = new GameObject($"Label_{i}");
            labelObj.transform.SetParent(transform);
            labelObj.transform.localPosition = Vector3.zero;
            labelObj.transform.localScale = Vector3.one;

            // 添加文本组件
            Text textComponent = labelObj.AddComponent<Text>();
            textComponent.text = labelText;
            textComponent.font = labelFont;
            textComponent.fontSize = fontSize;
            textComponent.color = labelColor;
            textComponent.alignment = TextAnchor.MiddleCenter;
            textComponent.horizontalOverflow = HorizontalWrapMode.Overflow;
            textComponent.verticalOverflow = VerticalWrapMode.Overflow;

            // 可选：添加背景
            if (showLabelBackground)
            {
                GameObject bgObj = new GameObject("Background");
                bgObj.transform.SetParent(labelObj.transform);
                bgObj.transform.localPosition = Vector3.zero;

                Image bgImage = bgObj.AddComponent<Image>();
                bgImage.color = backgroundColor;

                RectTransform bgRect = bgObj.GetComponent<RectTransform>();
                bgRect.SetAsFirstSibling();
                bgRect.sizeDelta = new Vector2(
                    textComponent.preferredWidth + backgroundPadding * 2,
                    textComponent.preferredHeight + backgroundPadding * 2
                );
            }

            labelObjects.Add(labelObj);
        }

        // 初始更新位置
        UpdateLabelPositions();
    }

    private void UpdateLabelPositions()
    {
        if (radarChart == null || radarChart.data == null ||
            labelObjects.Count != radarChart.data.axisCount)
            return;

        Vector2 center = rectTransform.rect.center;
        float radius = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height) * 0.5f;
        float angleStep = 360f / radarChart.data.axisCount;

        for (int i = 0; i < radarChart.data.axisCount; i++)
        {
            float angle = i * angleStep - 90; // 与雷达图计算一致
            Vector2 direction = radarChart.DirectionFromAngle(angle);

            // 计算标签位置（顶点方向偏移）
            Vector2 labelPos = center + direction * radius * labelOffset;

            // 根据方向微调锚点
            TextAnchor alignment = TextAnchor.MiddleCenter;
           /* if (Mathf.Abs(direction.x) > 0.5f)
            {
                alignment = direction.x > 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight;
            }
            else
            {
                alignment = direction.y > 0 ? TextAnchor.LowerCenter : TextAnchor.UpperCenter;
            }*/
           alignment=TextAnchor.MiddleCenter;

            // 更新标签位置和属性
            GameObject labelObj = labelObjects[i];
            labelObj.transform.localPosition = labelPos;

            Text textComponent = labelObj.GetComponent<Text>();
            if (textComponent != null)
            {
                textComponent.alignment = alignment;
            }
            /*
            // 更新背景位置
            if (showLabelBackground && labelObj.transform.childCount > 0)
            {
                RectTransform bgRect = labelObj.transform.GetChild(0).GetComponent<RectTransform>();
                if (bgRect != null)
                {
                    bgRect.sizeDelta = new Vector2(
                        textComponent.preferredWidth + backgroundPadding * 2,
                        textComponent.preferredHeight + backgroundPadding * 2
                    );
                }
            }*/
        }
    }

    private void DestroyLabels()
    {
        foreach (GameObject label in labelObjects)
        {
            if (label != null) Destroy(label);
        }
        labelObjects.Clear();
    }

    void OnDestroy()
    {
        DestroyLabels();
    }

    // 外部更新标签文本
    public void UpdateLabelText(int index, string newText)
    {
        if (index >= 0 && index < labelObjects.Count)
        {
            Text textComponent = labelObjects[index].GetComponent<Text>();
            if (textComponent != null)
            {
                textComponent.text = newText;
            }
        }
    }

    // 更新所有标签
    public void UpdateAllLabels(string[] newLabels)
    {
        if (newLabels.Length != labelObjects.Count)
        {
            Debug.LogWarning("新标签数量不匹配");
            return;
        }

        for (int i = 0; i < newLabels.Length; i++)
        {
            UpdateLabelText(i, newLabels[i]);
        }
    }
}
