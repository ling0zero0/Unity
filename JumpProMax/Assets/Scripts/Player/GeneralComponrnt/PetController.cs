using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetController : MonoBehaviour
{

   #region 目标与移动参数
    [Header("目标设置")]
    [SerializeField] private Transform target; // 玩家位置

    [Header("跟随参数")]
    [SerializeField] private Vector3 followOffset = Vector3.zero; // 跟随偏移
    [SerializeField] private float followSpeed = 3f; // 移动速度
    [SerializeField] private float maxFollowDistance = 5f; // 最大跟随距离
    [SerializeField] private float minFollowDistance = 1f; // 最小跟随距离
    #endregion

    #region 敌人检测参数
    [Header("敌人检测")]
    [SerializeField] private float enemyDetectRadius = 3f; // 敌人检测半径
    [SerializeField] private string enemyTag = "Enemy"; // 敌人标签
    [SerializeField] private LayerMask enemyLayer; // 敌人图层
    #endregion

    #region 动画与渲染
    [Header("动画参数")]
    [SerializeField] private string isAttackingParam = "IsAttack"; // 攻击动画参数

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Collider2D petCollider;
    #endregion

    #region 状态变量
    private Vector3 targetPosition; // 目标位置
    private bool isAttacking = false; // 是否正在攻击
    
    private Transform currentEnemy = null; // 当前攻击目标
    #endregion

    private void Awake()
    {
        // 获取必要组件
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        petCollider = GetComponent<Collider2D>();

        // 初始化触发器
        petCollider.isTrigger = true;
    }

    private void Update()
    {
        if (target == null) return;

        
        //点击鼠标左键
        if (Input.GetMouseButtonDown(0))
        {
            FlipSpriteHorizontally();
        }
        
        // 更新目标位置
        targetPosition = target.position + followOffset;
        
        if (isAttacking && currentEnemy != null)
        {
            //让宠物面对怪物位置
            
            return;
        }

        
        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);
        
        // 超出最大距离，直接传送到目标附近
        if (distanceToTarget > maxFollowDistance)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, 
                targetPosition, 
                followSpeed  * Time.deltaTime);
        }
        // 在最小和最大距离之间，平滑移动
        else if (distanceToTarget > minFollowDistance)
        {
            Vector3 newPosition = Vector3.MoveTowards(
                transform.position, 
                targetPosition, 
                followSpeed * Time.deltaTime);
            
            transform.position = newPosition;

            //FlipSpriteHorizontally();
        }
        
    }

    private void FlipSpriteHorizontally()
    {
        
        Vector3 newScale = transform.localScale;
        newScale.x *= -1;
        transform.localScale = newScale;

        float spriteWidth = spriteRenderer.sprite.bounds.size.x;
        // 补偿值 =  sprite 宽度 * 缩放变化（因为翻转时 scale.x 从 1→-1 或 -1→1，变化量是 ±2 倍原 scale 相关值，简单处理可直接用宽度乘以缩放的绝对值差 ）
        float offset = spriteWidth * Mathf.Abs(transform.localScale.x) * 0.5f; 
        
        Vector3 newPos = transform.position;
        newPos.x += (transform.localScale.x< 0) ? -offset : offset; 
        transform.position = newPos;
    }
    
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(enemyTag))
        {
            AttackEnemy(other.transform);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        StopAttack();
    }

    private void AttackEnemy(Transform enemy)
    {
        currentEnemy = enemy;
        isAttacking = true;
        animator.SetBool(isAttackingParam, true);
    }

    private void StopAttack()
    {
        currentEnemy = null;
        isAttacking = false;
        animator.SetBool(isAttackingParam, false);
    }

    // 用于编辑器调试
    private void OnDrawGizmosSelected()
    {
        // 绘制跟随范围
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(targetPosition, minFollowDistance);
        Gizmos.DrawWireSphere(targetPosition, maxFollowDistance);

        // 绘制敌人检测范围
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, enemyDetectRadius);
    }
}
