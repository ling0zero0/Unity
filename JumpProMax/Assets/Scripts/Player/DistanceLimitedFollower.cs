using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DistanceLimitedFollower : MonoBehaviour
{
    [Header("目标设置")] public Transform target; // 玩家

    [Header("跟随参数")] public Vector3 offset; // 目标偏移位置
    public float followSpeed = 3f; // 移动速度
    public float maxDistance = 5f; // 最大允许距离（超过此值开始跟随）
    public float stopDistance = 1f; // 停止距离（到达此范围后停止移动）

    private void Update()
    {
        if (target == null) return;

        // 计算目标位置（玩家位置 + 偏移）
        Vector3 targetPosition = target.position + offset;
        // 计算当前物体与目标位置的距离
        float distance = Vector3.Distance(transform.position, targetPosition);

        // 如果距离超过停止距离，但未超过最大距离，则不移动（保持在范围内）
        if (distance <= stopDistance) return;

        // 如果超过最大距离，则开始移动到目标位置
        if (distance > maxDistance)
        {
            // 平滑移动到目标位置
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                followSpeed * Time.deltaTime
            );
            
        }
    }
}
