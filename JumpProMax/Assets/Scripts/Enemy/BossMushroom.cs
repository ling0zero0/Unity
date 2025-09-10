using UnityEngine;
using System.Collections;

public class BossMushroom : MonoBehaviour
{
    public GameObject miniMushroomPrefab; // 小蘑菇预制体
    public float spawnRadius = 1f;        // 生成半径

    void Start()
    {
 
        //每秒调用10次生成方法（0.1秒间隔）
        InvokeRepeating("SpawnMiniMushroom", 0f, 0.2f);
        //InvokeRepeating("SpawnMiniMushroom", 0f, 1f);//
    }

    void SpawnMiniMushroom()
    {
        if (miniMushroomPrefab == null) return;

        // 计算随机生成位置（Boss周围）
        Vector2 randomPos = (Vector2)transform.position + Random.insideUnitCircle * spawnRadius;

        // 生成小蘑菇
        Instantiate(miniMushroomPrefab, randomPos, Quaternion.identity);
    }

    // 可选：Boss死亡时停止生成
    void OnDestroy()
    {
        CancelInvoke("SpawnMiniMushroom");
    }
}