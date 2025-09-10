using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class FlyiSkill : MonoBehaviour,IPlayerSkill
    {
        public string Name => "Flying";
        public bool IsUnlocked { get; set; } 
        public bool IsActive { get; set; }

        
        private SpriteRenderer sprite;
        private PlayerMovement player;
        private PlayerConfig config;
       
        //是否长按
        private bool isLongPress;
        private bool wasPressing;
        
        private float gravity; 
        private float flygravity;
        private float airFriction;
        public void Initialize(PlayerMovement player)
        {
            sprite=GetComponent<SpriteRenderer>();
            this.player = player;
            config= player.playerConfig;
            
            gravity = config.fallAcceleration;
            flygravity= config.fallAcceleration*0.01f;
            airFriction = config.airFriction;
            
            Lock();
        }

        private void  GetInput()
        {

            isLongPress=Input.GetKey(KeyCode.M);
        }
        public void Update()
        {
            wasPressing = isLongPress;
            GetInput();
    

            
            // 处理输入变化事件
            if (isLongPress && !wasPressing)
            {
                if (player.CurrentState == PlayerMovement.State.Fall)
                {
                    OnActivate();
                }
            }
            else if (!isLongPress && wasPressing)
            {
                OnDeactivate();
            }
            
        }

        public void FixedUpdate()
        {
            // 只在飞行状态下应用飞行逻辑
            if (!IsActive) return;
            
            // 如果角色落地，停止飞行
            if (player.isGround||player.isWall)
            {
                OnDeactivate();
            }
        
        }

        public void OnActivate()
        {
        
            IsActive = true;
            sprite.enabled = true;
            player.ChangePhysics(config.groundFriction,0,flygravity);
            
   
        }

        public void OnDeactivate()
        {
            IsActive = false;
            sprite.enabled = false;
            player.ChangePhysics(config.groundFriction,airFriction,gravity);
        }

        public void Unlock()
        {
            IsUnlocked = true;
            gameObject.SetActive(true);

        }

        public void Lock()
        {
            IsUnlocked = false;
            sprite.enabled = false;
            gameObject.SetActive(false);
        }
    }

}
