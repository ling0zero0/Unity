using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RadarChart : Graphic
{
    [Header("数据源")]
    [SerializeField]
    public RadarChartData data;

    [Header("外观设置")]
    //public Color axisColor = new Color(0, 0.8f, 1, 0.8f);
    public Color dataColor = new Color(0, 0.8f, 1, 0.8f);
    //[Range(0.1f, 1f)] public float axisWidth = 1f;
    [Range(0.1f, 1f)] public float dataLineWidth = 2f;

    [Header("背景层次设置")]
    [Range(1, 10)] public int backgroundLevels = 3; // 背景层级数量
    public Color backgroundColor = new Color(0.8f, 0.8f, 0.8f, 0.2f); // 背景颜色
    [Range(0.1f, 1f)] public float backgroundLineWidth = 0.3f; // 背景线宽

    // 缓存变量避免重复计算
    private Vector2 center;
    private float radius;
    private float angleStep;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (data == null || !data.IsValid() || data.axisCount < 3) return;

        // 初始化缓存变量

        center = rectTransform.rect.center;
        radius = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height) * 0.5f;
        angleStep = 360f / data.axisCount;

        // 1. 先绘制背景层次（确保在轴线下方）
        DrawBackgroundLevels(vh);

        // 2. 绘制轴线
        //DrawAxis(vh);

        // 3. 最后绘制数据多边形（在最上层）
        DrawDataPolygon(vh);
    }

    // 绘制背景层次（同心多边形）
    private void DrawBackgroundLevels(VertexHelper vh)
    {
        // 绘制多层背景（从外向内）
        for (int level = backgroundLevels; level >= 1; level--)
        {
            float radiusRatio = level / (float)backgroundLevels;// 计算半径比
            float levelRadius = radius * radiusRatio;

            // 存储当前层级的所有点
            Vector2[] levelPoints = new Vector2[data.axisCount];

            // 计算当前层级的所有点
            for (int i = 0; i < data.axisCount; i++)
            {
                float angle = i * angleStep - 90; // -90度开始
                Vector2 direction = DirectionFromAngle(angle);
                levelPoints[i] = center + direction * levelRadius;
            }

            // 绘制当前层级的连接线
            for (int i = 0; i < data.axisCount; i++)
            {
                int nextIndex = (i + 1) % data.axisCount;
                DrawLine(vh, levelPoints[i], levelPoints[nextIndex], backgroundColor, backgroundLineWidth);
            }
        }
    }

    // 从角度获取方向向量
    public Vector2 DirectionFromAngle(float angle)
    {
        float rad = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }

   /* private void DrawAxis(VertexHelper vh)
    {
        for (int i = 0; i < data.axisCount; i++)
        {
            float angle = i * angleStep - 90; // 第一个轴向上
            Vector2 direction = DirectionFromAngle(angle);
            Vector2 endPoint = center + direction * radius;

            // 绘制轴线
            DrawLine(vh, center, endPoint, axisColor, axisWidth);
        }
    }*/

    private void DrawDataPolygon(VertexHelper vh)
    {
        // 存储所有数据点
        List<Vector2> dataPoints = new List<Vector2>();

        // 计算所有数据点
        for (int i = 0; i < data.axisCount; i++)
        {
            float angle = i * angleStep - 90; // 修正角度计算
            Vector2 direction = DirectionFromAngle(angle);
            float normalizedValue = Mathf.Clamp01(data.values[i] / data.maxValue);
            Vector2 point = center + direction * radius * normalizedValue;
            dataPoints.Add(point);
        }

        // 绘制数据线
        DrawDataLines(vh, dataPoints);

        // 填充数据多边形
        FillDataPolygon(vh, dataPoints);
    }

    // 绘制数据线
    private void DrawDataLines(VertexHelper vh, List<Vector2> dataPoints)
    {
        // 绘制连接线
        for (int i = 0; i < data.axisCount; i++)
        {
            int nextIndex = (i + 1) % data.axisCount;
            DrawLine(vh, dataPoints[i], dataPoints[nextIndex], dataColor, dataLineWidth);
        }
    }

    // 填充数据多边形
    private void FillDataPolygon(VertexHelper vh, List<Vector2> points)
    {
        if (points.Count < 3) return;

        // 添加中心点
        int startIndex = vh.currentVertCount;
        AddVertex(vh, center, new Color(dataColor.r, dataColor.g, dataColor.b, 0.2f));

        // 添加边界点
        for (int i = 0; i < points.Count; i++)
        {
            AddVertex(vh, points[i], new Color(dataColor.r, dataColor.g, dataColor.b, 0.2f));
        }

        // 创建三角形扇：中心点连接边界点
        for (int i = 0; i < points.Count; i++)
        {
            int nextIndex = (i + 1) % points.Count;
            vh.AddTriangle(startIndex, startIndex + 1 + i, startIndex + 1 + nextIndex);
        }
    }

    // 添加顶点辅助方法
    private void AddVertex(VertexHelper vh, Vector2 position, Color color)
    {
        UIVertex vert = UIVertex.simpleVert;
        vert.position = position;
        vert.color = color;
        vh.AddVert(vert);
    }

    // 绘制线段（优化版）
    private void DrawLine(VertexHelper vh, Vector2 start, Vector2 end, Color color, float width)
    {
        Vector2 direction = (end - start).normalized;
        Vector2 perpendicular = new Vector2(-direction.y, direction.x) * width * 0.5f;

        int startIndex = vh.currentVertCount;

        // 添加四个顶点形成四边形
        AddVertex(vh, start - perpendicular, color);
        AddVertex(vh, start + perpendicular, color);
        AddVertex(vh, end + perpendicular, color);
        AddVertex(vh, end - perpendicular, color);

        // 添加两个三角形组成四边形
        vh.AddTriangle(startIndex, startIndex + 1, startIndex + 2);
        vh.AddTriangle(startIndex + 2, startIndex + 3, startIndex);

        // 添加端点盖帽
         DrawCircleCap(vh, start, color, width * 0.5f);
         DrawCircleCap(vh, end, color, width * 0.5f);
    }

    // 添加圆形盖帽（解决线段交接处缺口）
    private void DrawCircleCap(VertexHelper vh, Vector2 center, Color color, float radius)
    {
        int segments = 8; // 八边形近似圆形
        float angleStep = 360f / segments;

        int centerIndex = vh.currentVertCount;
        AddVertex(vh, center, color);

        // 添加圆周上的点
        for (int i = 0; i < segments; i++)
        {
            float angle = i * angleStep;
            Vector2 point = center + new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad) * radius,
                Mathf.Sin(angle * Mathf.Deg2Rad) * radius
            );
            AddVertex(vh, point, color);
        }

        // 创建三角形扇
        for (int i = 0; i < segments; i++)
        {
            int next = (i + 1) % segments;
            vh.AddTriangle(centerIndex, centerIndex + i + 1, centerIndex + next + 1);
        }
    }

    // 修改后，用数据类统一传参
    public void UpdateChart(RadarChartData newData)
    {
        if (newData == null || !newData.IsValid())
        {
            Debug.LogError("数据不合法！");
            return;
        }

        data = newData;
        SetVerticesDirty();
    }
}
