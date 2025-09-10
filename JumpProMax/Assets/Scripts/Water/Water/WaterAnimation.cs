using UnityEngine;

public class WaterAnimation : MonoBehaviour
{
    [Header("波纹参数")]
    public float waveSpeed = 0.5f; // 波纹滚动速度（X 轴方向）
    public float waveTiling = 1f;  // 纹理重复次数

    private Material waterMaterial; // 材质引用
    private Vector2 initialOffset;  // 初始纹理偏移

    void Start()
    {
        // 获取 Mesh Renderer 或 Sprite Renderer 的材质
        Renderer renderer = GetComponent<Renderer>();
        waterMaterial = renderer.material; // 兼容 Mesh/ Sprite

        // 记录初始偏移（避免被覆盖）
        initialOffset = waterMaterial.mainTextureOffset;
    }

    void Update()
    {
        // 计算新的偏移（沿 X 轴滚动）
        Vector2 newOffset = initialOffset;
        newOffset.x += waveSpeed * Time.deltaTime;

        // 应用到材质
        waterMaterial.mainTextureOffset = newOffset;

        // 调整 Tiling（可选）
        waterMaterial.mainTextureScale = new Vector2(waveTiling, waveTiling);
    }
}