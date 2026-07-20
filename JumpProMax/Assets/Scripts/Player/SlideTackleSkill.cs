using UnityEngine;

namespace Player
{
    [CreateAssetMenu(fileName = "SlideTackleSkill", menuName = "Skills/SlideTackleSkill")]
    public class SlideTackleSkill : ScriptableObject,IPlayerSkill
    {
        public string Name => "SlideTackle";
        public bool IsUnlocked { get; set; } = true;
        public bool IsActive { get; set; }

        private PlayerConfig playerConfig;
        private PlayerMovement player;

        //初始地面摩擦力
        private float initialFriction;
        
        public void Initialize(PlayerMovement player)
        {
            this.player = player;
            playerConfig = player.playerConfig;
            initialFriction = playerConfig.groundFriction;
            
            //Lock();
        }

        //如果按下右边shift

        public void Update()
        {
            if (Input.GetKey(KeyCode.RightShift))
            {
                if (player.isGround)
                {
                    OnActivate();
                }
                return;
            }

            
            OnDeactivate();
        }

        public void FixedUpdate()
        {
            
        }

        public void OnActivate()
        {
            IsActive = true;
            
            float direction = player.GetSpriterFlip ? -1 : 1;
            player.SetVelocityX(direction*15f);
            player.ChangePhysics(5f,playerConfig.airFriction,playerConfig.fallAcceleration);

        }
        

        public void OnDeactivate()
        {
            IsActive = false;
            player.ChangePhysics(initialFriction,playerConfig.airFriction,playerConfig.fallAcceleration);
        }

        public void Unlock()
        {
            IsUnlocked = true;
        }

        public void Lock()
        {
            IsUnlocked = false;
            
        }
    }
}
