using UnityEngine;

namespace Player
{
    [CreateAssetMenu(fileName = "DashSkill", menuName = "Skills/DashSkill")]
    public class DashSkill:ScriptableObject,IPlayerSkill
    {
        public string Name => "Dash";
        public bool IsUnlocked { get; set; } 
        public bool IsActive { get; set; } 
        
        private PlayerMovement player;
        private PlayerConfig config;
        
        [Header("Dash参数")]
        private float dashSpeed;
        private float dashDuration; 
        private float dashCoolDown;
        private float dashEndTime;  
        private float lastDash;//上一次dash时间点

        private float shadowInterval;  // 残影生成间隔（秒）
        private float lastShadowTime ; 
        
        float originalGravity ;
        float originGroundForce ;
        float originAirForce ;
        

        public void Initialize(PlayerMovement player)
        {
            this.player = player;
            config = player.playerConfig;
            
            dashDuration=player.playerConfig.dashTime;
            dashCoolDown=player.playerConfig.dashCooldown;
            dashSpeed=player.playerConfig.dashingPower;
            shadowInterval=player.playerConfig.shadowInterval;
            
            lastDash=0;
            
            originGroundForce = player.playerConfig.groundFriction;
            originAirForce = player.playerConfig.airFriction;
            originalGravity = player.playerConfig.fallAcceleration; 
 
            
            lastShadowTime = -shadowInterval;  // 初始为负，确保首次更新即可生成
            

            IsActive= false;
            Lock();

        }


        public void Update()
        {
            
            if (!IsUnlocked) return;
            
            HandleDashInput();
            HandleShadowPooling();
            HandleDashEnd();
            
           /* if (Input.GetKeyDown(KeyCode.LeftShift)&&!IsActive)
            {
                if (Time.time >= (lastDash + dashCoolDown))
                {
                    player.ChangePhysics(0,0,0);
                    AudioManager.Instance.PlaySound(SoundType.PlayerDash);
                    
                    IsActive = true;
                    player.isDashing = true;
                    player.isInvincible = true;
                    lastDash = Time.time;
                    dashEndTime = Time.time + dashDuration;
                    
                    Vector2 dashDirection = GetDashDirection();
                    player.SetVelocityX(dashDirection.x * dashSpeed);
                    player.SetVelocityY(0);
                }
 
            }
            
            //生成残影
            if (IsActive&&Time.time - lastShadowTime >= shadowInterval)
            {
                ShadowPool.instance.GetFormPool();
                lastShadowTime = Time.time;
            }
            
            //结束冲刺
            if (IsActive && Time.time >= dashEndTime)
            {
                player.ChangePhysics(originGroundForce, originAirForce, originalGravity);
                IsActive = false;
                player.isDashing = false;
                player.isInvincible = false;
                
                if(player.isGround)
                    player.SetVelocityX(0);
                // 禁用碰撞免疫
                //player.SetCollisionImmunity(false);
            }*/

        }
        #region Dash Input Handling
        private void HandleDashInput()
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) && !IsActive && Time.time >= (lastDash + dashCoolDown))
            {
                StartDash();
            }
        }
        private void StartDash()
        {
            player.ChangePhysics(0, 0, 0);
            AudioManager.Instance.PlaySound(SoundType.PlayerDash);

            IsActive = true;
            player.isDashing = true;
            player.isInvincible = true;
            
            lastDash = Time.time;
            dashEndTime = Time.time + dashDuration;

            Vector2 dashDirection = GetDashDirection();
            player.SetVelocityX(dashDirection.x * dashSpeed);
            player.SetVelocityY(0);
        }
        
        #endregion
        
        #region Shadow Pooling
        private void HandleShadowPooling()
        {
            if (IsActive && Time.time - lastShadowTime >= shadowInterval)
            {
                ShadowPool.instance.GetFormPool();
                lastShadowTime = Time.time;
            }
        }

        #endregion
        
        #region Dash End Handling

        private void HandleDashEnd()
        {
            if (IsActive && Time.time >= dashEndTime)
            {
                EndDash();
            }
        }
        private void EndDash()
        {
            player.ChangePhysics(originGroundForce, originAirForce, originalGravity);
            IsActive = false;
            player.isDashing = false;
            player.isInvincible = false;

            if (player.isGround)
                player.SetVelocityX(0); // 地面时停止水平速度
        }

        #endregion
        
        public void FixedUpdate()
        {
            
        }
        
        private Vector2 GetDashDirection()
        {
            if (Mathf.Abs(player.basicInput.Move.x) > 0.1f)
            {
                return new Vector2(player.basicInput.Move.x, 0);
            }
            
            return player.GetSpriterFlip ? Vector2.left : Vector2.right;
        }
        
        public void Unlock()
        {
            IsUnlocked = true;
        }

        public void Lock()
        {
            IsUnlocked = false;
        }

        public void OnActivate()
        {
            IsActive = true;
        }

        public void OnDeactivate()
        {
            IsActive = false;
        }
    }
    
}