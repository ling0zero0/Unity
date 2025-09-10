using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteFlipFix : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    
    // 记录原始的缩放和位置，用于复位等操作
    private Vector3 originalScale;
    private Vector3 originalPosition; 

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        originalPosition = transform.position;
    }

    
    // 水平翻转精灵并补偿位置
    private void FlipSpriteHorizontally()
    {
        // 翻转缩放
        Vector3 newScale = transform.localScale;
        newScale.x *= -1;
        transform.localScale = newScale;

        // 计算位置补偿：这里假设精灵宽度为 spriteRenderer.sprite.bounds.size.x
        // 翻转后，根据缩放变化，调整位置避免“跑位”
        float spriteWidth = spriteRenderer.sprite.bounds.size.x;
        // 补偿值 =  sprite 宽度 * 缩放变化（因为翻转时 scale.x 从 1→-1 或 -1→1，变化量是 ±2 倍原 scale 相关值，简单处理可直接用宽度乘以缩放的绝对值差 ）
        float offset = spriteWidth * Mathf.Abs(transform.localScale.x) * 0.5f; 
        
        // 水平方向补偿位置（如果是 2D 游戏，一般改 x 轴；3D 场景根据实际调整 ）
        Vector3 newPos = transform.position;
        newPos.x += (transform.localScale.x > 0) ? -offset : offset; 
        transform.position = newPos;
    }

    // 复位方法（可选，比如需要恢复原始状态时调用 ）
    public void ResetSprite()
    {
        transform.localScale = originalScale;
        transform.position = originalPosition;
    }
}
