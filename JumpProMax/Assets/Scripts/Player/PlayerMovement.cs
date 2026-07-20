using System.Collections;
using System;
using System.Collections.Generic;
//using System.Drawing;
using UnityEngine;
using UnityEngine.UI;

namespace Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(SpriteRenderer))]
    public class PlayerMovement : MonoBehaviour, IPlayerController
    {
        public PlayerConfig playerConfig;
        private Rigidbody2D rb;
        private CapsuleCollider2D cd;
        public SpriteRenderer sprite;
        public bool GetSpriterFlip
        {
            get { return sprite.flipX; }//0 右边；1左边
            set { sprite.flipX = value; }
        }
        
        public Animator anim;
        
        public BasicInput basicInput;//玩家输入
        public Vector2 frameVelocity;//帧内速度
        
        private RaycastHit2D wallHit; // 检测到的墙面信息
        public RaycastHit2D WallHit => wallHit;

        public float RuntimeGroundFriction { get; private set; }
        public float RuntimeAirFriction { get; private set; }
        public float RuntimeFallAcceleration { get; private set; }

        [Header("UI的组件")]
        public Image cdImage;
        
        [Header("检测点")]
        public Transform killPoint;
        public Transform wallCheck;
        
        [Header("当前状态")]
        public bool isGround;
        public bool isInvincible;
        public bool isStiff;
        public bool isDashing;
        public bool isWall;
        public enum State
        {
            SlidingShovel,
            Run,
            Squat,
            Idle,
            Jump,
            DoubleJump,
            Fall,
            ClimbWall,
            Dash,
            Stiff,
            Fly,
            
            Dead
        }
        
        public State CurrentState=State.Idle;
        public State previousState;
        
        public SkillManager skillManager; // 技能管理器引用     
        public GameObject blood;//血液粒子特效
        public HealthBar healthBar;
        
        bool collisionRayDetection;//碰撞检测射线触发
        float time;//当前时间
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            cd = GetComponent<CapsuleCollider2D>();
            sprite = GetComponent<SpriteRenderer>();
            anim = GetComponent<Animator>();

            if (playerConfig != null)
            {
                RuntimeGroundFriction = playerConfig.groundFriction;
                RuntimeAirFriction = playerConfig.airFriction;
                RuntimeFallAcceleration = playerConfig.fallAcceleration;
            }

            if (skillManager == null) skillManager = GetComponentInChildren<SkillManager>(true);

        }
        
        void Start()
        {
            if (playerConfig == null)
            {
                Debug.LogError("PlayerMovement requires a PlayerConfig.", this);
                enabled = false;
                return;
            }

            if (skillManager == null)
            {
                Debug.LogError("PlayerMovement requires a SkillManager.", this);
                enabled = false;
                return;
            }

            skillManager.InitializeWithPlayer(this);
            collisionRayDetection = Physics2D.queriesStartInColliders;//允许从碰撞体内部开始发射 默认值true
        }
    
        private void GameInput()
        {
             if (isStiff) return;
             if(isDashing) return;
             
             basicInput = new BasicInput
            {
                jumpDown = Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.C),
                jumpHold = Input.GetButton("Jump") || Input.GetKey(KeyCode.C),
                Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"))
            };
            //if (true)
            {
                basicInput.Move.x = Mathf.Abs(basicInput.Move.x) < 0.1f ? 0 : Mathf.Sign(basicInput.Move.x);
                basicInput.Move.y = Mathf.Abs(basicInput.Move.y) < 0.3f ? 0 : Mathf.Sign(basicInput.Move.y);
            }
            // 跳跃缓冲机制
            if (basicInput.jumpDown)
            {
                jumpToConsume = true;
                timeJumpWasPressed = time;
            }
        }
    
        void Update()
        {
            time +=Time.deltaTime;
            
            // 处理输入
            GameInput();
            UpdateState();

            HandleSpriteFlip();
            if(CurrentState!=previousState)
                UpdateAnimationState();

        }
       
        private void FixedUpdate()
        {// 处理物理相关状态
     
            CheckCollisions();

            /*if (skillManager.IsSkillUnlock("Wall Climb")) 
                WallCollisionCheck();*/
            
            HandleJump();
            ApplyMovement();
  
            Enemy();
        }

        private void UpdateState()
        {
            previousState = CurrentState;

            if (isDashing)
            {
                CurrentState = State.Dash;
                return;
            }

            if (isStiff)
            {
                CurrentState = State.Stiff;
                return;
            }
            
            if (isGround)
            {
                CurrentState=basicInput.Move.x==0?State.Idle:State.Run;

                if (basicInput.Move.y < 0)
                {
                    CurrentState = State.Squat;
                    return;
                }
                
                if (skillManager.IsSkillActive("SlideTackle"))
                {
                    CurrentState = State.SlidingShovel;
                    return;
                }
                
            }

            if (!isGround)
            {
                if (isWall)
                {
                    CurrentState = State.ClimbWall;
                    return;
                }


                if (rb.linearVelocity.y > 0)
                { 
                    CurrentState = State.Jump;
                    if (maxJumps == 2 && JumpsLeft == 0) 
                        CurrentState = State.DoubleJump;
                }
                
                else if (rb.linearVelocity.y < 0)
                {
                        if(skillManager.IsSkillActive("Flying"))
                            CurrentState = State.Fly;
                        else 
                            CurrentState = State.Fall;

                }
                
                
 

            }
            
            
        }

        private void UpdateAnimationState()
        { 
            anim.SetBool("IsWall", isWall);
            anim.SetBool("Grounded", isGround);
            
            anim.SetBool("IsKnock", isStiff); 
            anim.SetFloat("State",(float)CurrentState);
  

        }

        private void HandleSpriteFlip()
        {
            if(basicInput.Move.x!=0) 
                sprite.flipX= basicInput.Move.x<0;
                
        }
        #region Collisions
    
        private float frameLeftGrounded = float.MinValue;//帧内是否接触地面
        private void CheckCollisions()
        {
            Physics2D.queriesStartInColliders = false;
    
            // 地面 天花板
            bool groundHit = Physics2D.CapsuleCast(
                cd.bounds.center, 
                cd.size, 
                cd.direction, 
                0, 
                Vector2.down, 
                playerConfig.rayGround, 
                playerConfig.ground);
            bool ceilingHit = Physics2D.CapsuleCast(
                cd.bounds.center, 
                cd.size, cd.direction, 
                0, 
                Vector2.up, 
                playerConfig.rayGround, 
                playerConfig.ground);
    
            if (ceilingHit) frameVelocity.y = Mathf.Min(0, frameVelocity.y);
    
            // Landing soon
            if (!isGround && groundHit)
            {
                isGround = true;
                coyoteUsable = true;
                bufferedJumpUsable = true;
                endedJumpEarly = false;
                
                ResetJumps(); 
                
                GroundedChanged?.Invoke(true, Mathf.Abs(frameVelocity.y));
            }
    
            //Trigger the jump cache
            else if (isGround && !groundHit)
            {
                isGround = false;
                frameLeftGrounded = time;
                GroundedChanged?.Invoke(false, 0);
            }
    
            Debug.DrawRay(cd.bounds.center, Vector2.up * playerConfig.rayGround, Color.red);
            Debug.DrawRay(cd.bounds.center, Vector2.down * playerConfig.rayGround, Color.red);
    
            Physics2D.queriesStartInColliders = collisionRayDetection;
        }

        public bool WallCollisionCheck()
        {
            Vector2 rayOrigin = wallCheck != null ? wallCheck.position : transform.position;
            Vector2 rayDirection = new Vector2(GetSpriterFlip?-1:1, 0);
            wallHit = Physics2D.Raycast(
                rayOrigin, 
                rayDirection, 
                playerConfig.wallDetectionDistance, 
                playerConfig.wall
            );
            return wallHit;
        }
        private void OnCollisionEnter2D(Collision2D other)
        {
            if (isInvincible) return;
            
            if (other.gameObject.CompareTag("Trap"))
            {
                healthBar.TakeDamage(10);
                frameVelocity.x = playerConfig.xSpeedOfImpact;
                frameVelocity.y = playerConfig.ySpeedOfImpact;
                isStiff=true;
                isInvincible = true;
                AudioManager.Instance.PlaySound(SoundType.PlayerHit);
                Invoke("Knockback", playerConfig.knockStiffTime);
                Invoke("Invincible", playerConfig.invincibleDuration);
            }
            
        }
        void Knockback() => isStiff = false;
        void Invincible() => isInvincible = false;


        #endregion
    
        #region Jumping
    
        private bool jumpToConsume;//按下jump
        private bool bufferedJumpUsable;//跳跃输入缓冲
        public bool endedJumpEarly;//跳跃提前结束
        private bool coyoteUsable;//能够使用跳空
        private float timeJumpWasPressed;//跳跃按下时间
        public int maxJumps = 1;
        public int JumpsLeft;
        private bool HasBufferedJump => bufferedJumpUsable && time < timeJumpWasPressed + playerConfig.jumpBufferTime;
        private bool CanUseCoyote => coyoteUsable && !isGround && time < frameLeftGrounded + playerConfig.coyoteTime;
    
        private void HandleJump()
        {
            if (!endedJumpEarly && !isGround && !basicInput.jumpHold && rb.linearVelocity.y > 0) endedJumpEarly = true;
    
            if (!jumpToConsume && !HasBufferedJump) return;
    
            if (isGround || CanUseCoyote) ExecuteJump(playerConfig.groundContactJumpingForce);
            
            else if (JumpsLeft!=maxJumps&&JumpsLeft>=1)
            {
    
                ExecuteJump(playerConfig.doubleJumpForce);
                //skillManager.IsSkillUnlock("Double Jump")
            }
    
            jumpToConsume = false;
        }
    
        private void ExecuteJump(float jumpForce )
        {
            
            JumpsLeft--;
            endedJumpEarly = false;
            timeJumpWasPressed = 0;
            bufferedJumpUsable = false;
            coyoteUsable = false;
            frameVelocity.y = jumpForce;
            AudioManager.Instance.PlaySound(SoundType.PlayerJump);
            Jumped?.Invoke();
        }
        
        public void ResetJumps() => JumpsLeft = maxJumps;
        public void SetMaxJumps(int count) => maxJumps = count;
        #endregion
        
        #region Interface

        public Vector2 FrameInput => basicInput.Move;
        
        public Vector2 Velocity
        {   get => frameVelocity;
            set => frameVelocity = value;}
        
        public void SetVelocityX(float inputX) => frameVelocity.x = inputX;
        public void SetVelocityY(float inputY) => frameVelocity.y = inputY;
        
        
        public event Action<bool, float> GroundedChanged;
        public event Action Jumped;

        public void TriggerJumpEvent() => Jumped?.Invoke();
        
        #endregion
        public void ApplyMovement() => rb.linearVelocity = frameVelocity;
        
        public void ChangePhysics(float groundFriction, float airFriction, float gravity)
        {
            RuntimeGroundFriction = groundFriction;
            RuntimeAirFriction = airFriction;
            RuntimeFallAcceleration = gravity;
        }
        
        private void Enemy()
        {
            Collider2D enemy = Physics2D.OverlapBox(killPoint.position, new Vector3(0.75f, 0.66f, 0f), 0f, LayerMask.GetMask("Enemy"));
            if (enemy)
            {
                GameObject xue=Instantiate(blood, killPoint.position, Quaternion.identity);//实例化
                Destroy(xue, 2f);  // 自动销毁特效
                Destroy(enemy.gameObject, 0.2f);
                frameVelocity = new Vector2(0f, playerConfig.groundContactJumpingForce);
            }
    
        }
        
    }
   
 
    
    
    public interface IPlayerController
    {
        public event Action<bool, float> GroundedChanged;
        
        //public event Action Jumped;
        
        public Vector2 FrameInput { get; }
        public Vector2 Velocity { get; set;}

        
        
        
        
    }
    public struct BasicInput
    {
        public bool jumpDown;
        public bool jumpHold;
        public Vector2 Move;
        
    }
}

