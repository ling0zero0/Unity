using UnityEngine;
namespace Player
{
    [CreateAssetMenu(fileName = "BasicSkill", menuName = "Skills/BasicSkill")]
    public class BasicSkill:ScriptableObject,IPlayerSkill
    {
        public string Name => "Basic Movement";
        public bool IsUnlocked { get; set; } = true;
        public bool IsActive { get; set; } = false;

        private PlayerMovement player;
        private PlayerConfig config;
        private bool wasMoving;
        
        public void Initialize(PlayerMovement player)
        {
            this.player = player;
            config = player.playerConfig;

        }

        public void Update() { }

        public void FixedUpdate()
        {
            HandleDirection();
            HandleGravity();
              
        }

        private void HandleDirection()
        {
            if (player.CurrentState == PlayerMovement.State.Dash) return;
            
            float moveInput = player.basicInput.Move.x;
            bool isMoving = Mathf.Abs(moveInput) > Mathf.Epsilon;
            bool shouldMove = isMoving && player.isGround;
            
            // 音频状态管理
            if (shouldMove != wasMoving)
            {
                if (shouldMove) 
                    AudioManager.Instance.PlaySound(SoundType.GassWalk);
                else 
                    AudioManager.Instance.StopSound(SoundType.GassWalk);
                wasMoving = shouldMove;
            }
            
            // 移动逻辑
            if (isMoving)
            {
                float targetSpeed = moveInput * config.maxSpeed;
                player.SetVelocityX(Mathf.MoveTowards(
                    player.Velocity.x, 
                    targetSpeed,
                    config.horizontalAcceleration * Time.fixedDeltaTime)
                );
            }
            else
            {
                float deceleration = player.isGround
                    ? player.RuntimeGroundFriction
                    : player.RuntimeAirFriction;
                player.SetVelocityX(Mathf.MoveTowards(
                    player.Velocity.x, 
                    0f, 
                    deceleration * Time.fixedDeltaTime)
                );
            }

            IsActive = isMoving;
            
        }
        
        private void HandleGravity()
        {
            if (player.isGround && player.Velocity.y <= 0f)
            {
                player.SetVelocityY( player.playerConfig.groundingAttackForce);
            }
            else
            {
                float gravity = player.RuntimeFallAcceleration;
                bool isRising = player.Velocity.y > 0f;
                
                if (player.endedJumpEarly && isRising)
                {
                    gravity *= config.jumpEndEarlyGravityModifier;
                }

                player.SetVelocityY(Mathf.MoveTowards(
                    player.Velocity.y, 
                    -config.maxFallSpeed, 
                    gravity * Time.fixedDeltaTime)
                );
                
            }
        }

        public void Unlock()
        {
            IsUnlocked= true;
        }

        public void Lock()
        {
            IsUnlocked = false;
        }

        public void OnActivate()
        {
            
        }

        public void OnDeactivate()
        {
        }
    
    }
    
}
