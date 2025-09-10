using UnityEngine;
namespace Player
{
    [CreateAssetMenu]
    public class PlayerConfig: ScriptableObject
    {
     
        [Header("移动参数")]
        public float maxSpeed = 15f;
        public float horizontalAcceleration = 100f;
        public float groundFriction = 80f;
        public float airFriction = 10f;
        
 
        [Header("跳跃参数")]
        public float fallAcceleration = 30;
        public float groundingAttackForce = -10;
        public float maxFallSpeed = 30;
        public float jumpEndEarlyGravityModifier = 1.5f;

        public float groundContactJumpingForce = 15f;
        public float jumpBufferTime = 0.1f;
        public float coyoteTime = 0.1f;


        [Header("二段跳参数")] 
        public int jumpCount = 2;
        public float doubleJumpForce = 20f;
        

        [Header("冲刺参数")]
        public float dashingPower = 20f;
        public float dashTime = 0.5f;
        public float dashCooldown = 1f;
        public float shadowInterval= 0.05f;  // 残影生成间隔（秒）
        
        [Header("墙壁技能配置")]
        public float wallClimbSpeed = 3f;        // 爬墙速度
        public float maxClimbTime = 2f;          // 最大爬墙时间
        public float wallJumpForce = 10f;        // 登墙跳力量
        public float wallReboundTime = 0.2f;     // 墙壁反弹时间
        public float wallSlideSpeed = 2f;        // 墙壁滑落速度

        [Header("爬墙")]
        public float wallDetectionDistance = 0.5f;
        public float wallSlideSpeedMax = 3f;
        public float wallStickTime = 0.25f;
        
        [Header("碰撞检测参数")]
        public float rayGround = 0.7f;
        public LayerMask player;
        public LayerMask ground;
        public LayerMask wall;
        
        public float invincibleDuration = 1f;//无敌时间
        public float knockStiffTime = 0.8f;//碰撞后僵直时间
        public float ySpeedOfImpact = 20;//碰撞时的Y速度
        public float xSpeedOfImpact = 0;//碰撞时的X速度


      
        
    }
    
}