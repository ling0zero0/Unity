
using UnityEngine;

namespace Player
{
    [CreateAssetMenu(fileName = "DoubleJumpSkill", menuName = "Skills/DoubleJumpSkill")]
    public class DoubleJumpSkill :ScriptableObject,IPlayerSkill
    {
        public string Name => "Double Jump";
        public bool IsUnlocked { get; set; } 
        public bool IsActive { get; set; } 

        private PlayerMovement player;

        public void Initialize(PlayerMovement player)
        {   
            this.player = player;
        }

        public void Update()
        {
            //进入多段跳特有的逻辑 特效、音效
            //if (player.JumpsLeft != player.maxJumps && player.JumpsLeft >= 1)
        }

        public void FixedUpdate()
        { }
        
        public void Unlock()
        {
            IsUnlocked = true;
            player.SetMaxJumps(player.playerConfig.jumpCount); 
            player.ResetJumps(); 
        }

        public void Lock()
        {
            IsUnlocked = false;
            player.SetMaxJumps(1);
            player.ResetJumps();
        }

        public void OnActivate()
        {

            
        }

        public void OnDeactivate()
        {
            

           
        }
        
    }
}
