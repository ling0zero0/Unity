using UnityEngine;
using UnityEngine.PlayerLoop;

namespace Player
{
    [CreateAssetMenu(fileName = "WallClimbSkill", menuName = "Skills/WallClimbSkill")]
    public class WallClimbSkill:ScriptableObject,IPlayerSkill
    {
        public string Name => "Wall Climb";
        public bool IsUnlocked { get; set; } = false;
        public bool IsActive { get; set; }

        private PlayerMovement player;
        private PlayerConfig config;
        
        private RaycastHit2D wallHit; // 检测到的墙面信息
        private Vector2 wallNormal;   // 墙面法线方向
        //初始重力
        private float initialGravity;
        
        private bool wallDirection;// 墙壁在角色的方向 true为左，false为右
        private float climbSpeed = 4f; // 爬墙速度
        private float wallJumpForce = 5f; // 墙跳力度


        public void Initialize(PlayerMovement player)
        {
            this.player = player;
            config=player.playerConfig;

            initialGravity = config.fallAcceleration;
            climbSpeed = config.wallClimbSpeed;
            wallJumpForce = config.wallJumpForce;          
            IsUnlocked = false;
            IsActive = false;

        }

        public void Update()
        {
 
           /* if (player.previousState == PlayerMovement.State.ClimbWall
                && player.CurrentState != player.previousState)
            {
                OnDeactivate();
            }*/
            //if(player.CurrentState!=PlayerMovement.State.ClimbWall) return;
            
            if (!IsActive&&player.CurrentState==PlayerMovement.State.ClimbWall)
            {
                wallDirection = player.GetSpriterFlip;
                StartClimbing();
            }
            else if (IsActive)
            {
                if (player.CurrentState!=PlayerMovement.State.ClimbWall)
                {
                    OnDeactivate();
                    return;
                }
                HandleClimbing();

                if (player.FrameInput.y!=0)
                {
                    float temp = player.FrameInput.y < 0 ? -2f : 1f; 
                    player.SetVelocityY( temp*climbSpeed);
                    player.SetVelocityX((wallDirection?-1:1)*10f);
                }
                // 处理墙跳
                if (Input.GetKeyDown(KeyCode.B))
                {
    
                    WallJump();
       
                }

       
                
            }
        }

        public void FixedUpdate()
        {
           player.isWall=player.WallCollisionCheck()&&!player.isGround;

        }
        public void Unlock()
        {
            IsUnlocked= true;
        }

        public void Lock()
        {
            IsUnlocked= false;
        }

        public void OnActivate()
        {
            IsActive = true;
            player.ChangePhysics(config.groundFriction,config.airFriction,10f);
            
        }

        public void OnDeactivate()
        {
            IsActive = false;
            player.ChangePhysics(config.groundFriction,config.airFriction,initialGravity);
        }
        

        private void StartClimbing()
        {
            OnActivate();
            player.SetVelocityY(0);
            // 调整玩家位置使其贴墙         
            float offset = config.wallDetectionDistance - wallHit.distance;
            player.transform.position += new Vector3(wallNormal.x * offset, 0, 0);
        }

        private void HandleClimbing()
        {
            
            // 处理转向逻辑
            float temp = wallDirection  ? -1 : 1;

            if (temp * player.FrameInput.x < 0)
            {
                player.SetVelocityX(2f*player.basicInput.Move.x);
                OnDeactivate();
            }

        }

        private void WallJump()
        {
            
            // 应用墙跳力
            player.frameVelocity.x= (player.sprite.flipX? 1: -1) *wallJumpForce;
            player.frameVelocity.y= wallJumpForce;
            
            // 翻转玩家朝向
            player.sprite.flipX = !player.sprite.flipX;

        }
    }
    
    
}