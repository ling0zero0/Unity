using System.Collections;
using Player;
using UnityEngine;
using Player.GeneralComponrnt;

public class HeroControl : MonoBehaviour
{
    private Rigidbody2D rb;
    public Vector2 velocity;
    private Collider2D col;
    private SpriteRenderer sprite;
    private Animator anim;

    // 枚举状态机
    public enum State
    {
        Run,
        Idle,
        Jump,
        Fall,
        Attack,
        RemoteAttack,
        Land,
    }

    private int SetStateAnim()
    {
        return (int)CurrentState;
    }
    public State CurrentState { get; private set; }=State.Idle;
    public State NowState;

    [Header("基本配置")]
    public PlayerConfig playerConfig;

    [Header("Input")]
    private Vector2 movementInput;
    private IInputProvider inputProvider;
    private bool attackInput;
    
    public Coroutine attackResetRoutine;//攻击重置协程

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.2f;
    
    public bool isGrounded;
    private float fixedDeltaTime;//固定时间步长
    
    // 动画哈希ID
    private static readonly int IsAttackHash = Animator.StringToHash("IsAttack");
    private static readonly int IsMoveHash = Animator.StringToHash("IsMove");
    private static readonly int IsJumpHash = Animator.StringToHash("IsJump");
    private static readonly int IsGroundHash = Animator.StringToHash("IsGround");
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        
        fixedDeltaTime = Time.fixedDeltaTime;
    }

    void Start()
    {
        inputProvider = InputManager.Instance.GetPlayerInput();
    }

    void Update()
    {
        if(NowState==State.Idle&&CurrentState==State.Run)
            AudioManager.Instance.PlaySound(SoundType.Run);
        if(CurrentState!=State.Run)
            AudioManager.Instance.StopSound(SoundType.Run);

        

        NowState = CurrentState;

        GatherInput();

        HandleStateTransitions();
        UpdateAnimation();
    }

    
    void FixedUpdate()
    {
        UpdateGroundStatus();
        ApplyMovementPhysics();
    }


    private void FixedTransform()
    {
        float temp = GetSpriterFlip ? -1 : 1;
        temp *= 4;
        transform.position= new Vector3(transform.position.x+temp,transform.position.y,0);
    }
    private void GatherInput()
    {
        if (CurrentState == State.Attack) return;
        
        movementInput = inputProvider.MovementDirection();
        attackInput = Input.GetKeyDown(KeyCode.N);
    }
    
    private void HandleStateTransitions()
    {
        //如果输入空格
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SetState(State.RemoteAttack);
            AudioManager.Instance.PlaySound(SoundType.RemoteAttack);
            
            return;
        }

        // 攻击状态优先级最高
        if (attackInput && isGrounded && CurrentState != State.Attack)
        {
            SetState(State.Attack);
            AudioManager.Instance.PlaySound(SoundType.BasicAttack);
            
            if (attackResetRoutine != null) StopCoroutine(attackResetRoutine);
            attackResetRoutine = StartCoroutine(ResetAttackState());
            return;
        }
        
        if (CurrentState == State.Attack) return;
        
        if (movementInput.y > 0.5f && isGrounded)
        {
            SetState(State.Jump);
            if(CurrentState==State.Jump&&NowState!=State.Jump)
                AudioManager.Instance.PlaySound(SoundType.PlayerJump);
            
            velocity.y = playerConfig.groundContactJumpingForce;
            return;
        }
        
        if (!isGrounded)
        {
            SetState(velocity.y > 0 ? State.Jump : State.Fall);
            if(CurrentState==State.Fall&&NowState==State.Jump)
                AudioManager.Instance.PlaySound(SoundType.Jump);
            
            return;
        }
        
        SetState(Mathf.Abs(movementInput.x) > 0.1f ? State.Run : State.Idle);

    }

    private IEnumerator ResetAttackState()
    {
        yield return new WaitForSeconds(2f);
        SetState(State.Idle);
        attackResetRoutine = null;
    }
    
    private void UpdateGroundStatus()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    
    private void SetState(State newState)
    {
        if (CurrentState == newState) return;
        CurrentState = newState;
    }
    public void SetVelocity(Vector2 newVelocity) => rb.linearVelocity = newVelocity;

    public bool GetSpriterFlip
    {
        get { return sprite.flipX; }
        set { sprite.flipX = value; }
    }

    private void HandleDirection()
    {
        
        if (movementInput.x == 0)
        {
            float friction = isGrounded ? playerConfig.groundFriction : playerConfig.airFriction;
            velocity.x= Mathf.MoveTowards(velocity.x, 0, friction * fixedDeltaTime);
        }

        else
        {
            float targetSpeed = movementInput.x * playerConfig.maxSpeed;
            velocity.x= Mathf.MoveTowards(velocity.x, targetSpeed, playerConfig.horizontalAcceleration * fixedDeltaTime);

        }
        
        if (Mathf.Abs(movementInput.x) > 0.1f)
        {
            GetSpriterFlip =velocity.x<0;
        }
        
    }

    private void HandleGravity()
    {
        if (!isGrounded)
        {
            velocity.y = Mathf.MoveTowards( 
                velocity.y, 
                -playerConfig.maxFallSpeed, 
                playerConfig.fallAcceleration * fixedDeltaTime
            );
        }
        else if (CurrentState != State.Jump) // 确保落地时y速度为0
        {
            velocity.y = 0;
        }
    }

    private void ApplyMovementPhysics()
    {
        if (CurrentState == State.Attack)
        {
            //velocity.x = 1.5f;
            
            SetVelocity(velocity);
            return;
        }

        HandleDirection();
        HandleGravity();
        SetVelocity(velocity);
    }
    private void UpdateAnimation()
    {
        anim.SetBool(IsGroundHash, isGrounded);
        anim.SetBool(IsAttackHash, CurrentState == State.Attack);
        if (CurrentState == State.Attack) return;
        
        anim.SetFloat("StateAnim", (float)CurrentState);    

        
    }

    // 可视化地面检测点
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
