using UnityEngine;

namespace Player
{
    public class AnimatorPlayer : MonoBehaviour
    {
        [SerializeField] private Animator anim;
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private ParticleSystem jumpParticles;
        [SerializeField] private ParticleSystem launchParticles;
        [SerializeField] private ParticleSystem moveParticles;
        [SerializeField] private ParticleSystem landParticles;
        [SerializeField] private AudioClip[] footsteps;
       
       
        private IPlayerController player;
        
        [SerializeField, Range(-10f, 30f)] private float maxTilt = -2;//最大倾斜角度
        [SerializeField, Range(1f, 200f)] private float tiltSpeed = 2;//倾斜速度
        
        private bool grounded;
        private AudioSource source;
        private ParticleSystem.MinMaxGradient currentGradient;//当前粒子颜色
        
        private static readonly int GroundedKey = Animator.StringToHash("Grounded");
        private static readonly int IdleSpeedKey = Animator.StringToHash("IdleSpeed");
        private void Awake()
        {
            source = GetComponent<AudioSource>();
            player = GetComponentInParent<IPlayerController>();
            if (player == null)
            {
                Debug.LogError("未能获取到IPlayerController的实例，PlayerAnimator功能将受影响！", this);
            }
        }

        private void OnEnable()//启动时调用
        {
            if (player != null) player.GroundedChanged += OnGroundedChanged;
            if (moveParticles != null) moveParticles.Play();
        }
        
        private void OnDisable()//结束时调用
        {
            if (player != null) player.GroundedChanged -= OnGroundedChanged;
            if (moveParticles != null) moveParticles.Stop();
        }

        private void Update()
        {
            if (player == null) return;
            DetectGroundColor();
            HandleSpriteFlip();
            HandleIdleSpeed();
            //HandleCharacterTilt();
            
        }
        private void DetectGroundColor()
        {
            var hit = Physics2D.Raycast(transform.position, Vector2.down, 0.3f);


            if (!hit || hit.collider.isTrigger || !hit.transform.TryGetComponent(out SpriteRenderer r)) return;
            var color = r.color;
            currentGradient = new ParticleSystem.MinMaxGradient(color * 0.9f, color * 1.2f);
            SetColor(moveParticles);
        }
        private void SetColor(ParticleSystem ps)
        {
            if (ps == null) return;
            var main = ps.main;
            main.startColor = currentGradient;
        }
        
        private void HandleSpriteFlip()
        {
            if (sprite != null && player.FrameInput.x != 0) sprite.flipX = player.FrameInput.x < 0;
            //if (player.FrameInput.x != 0) sprite.flipX = player.Velocity.x < 0;
                
        }
        
        private void HandleIdleSpeed()
        {
 
            var inputStrength = Mathf.Abs(player.FrameInput.x);
            //anim.SetFloat(IdleSpeedKey, Mathf.Lerp(1, maxIdleSpeed, inputStrength));

            if (anim == null || moveParticles == null) return;

            if (grounded)
            {
                anim.SetFloat(IdleSpeedKey,player.FrameInput.x);
                moveParticles.transform.localScale = Vector3.MoveTowards(
                    moveParticles.transform.localScale, 
                    Vector3.one * inputStrength,
                    2 * Time.deltaTime);
            }
            else
            {
                anim.SetBool(GroundedKey,grounded);
            }

        }
        
        private void HandleCharacterTilt()
        {
                var runningTilt = grounded ? Quaternion.Euler(0, 0, maxTilt * player.FrameInput.x) : Quaternion.identity;
                anim.transform.up = Vector3.RotateTowards(
                    anim.transform.up,
                    runningTilt * Vector2.up,
                    tiltSpeed * Time.deltaTime,
                    0f);
            
        }

        private void OnGroundedChanged(bool groundedtemp, float impact)
        {
            grounded = groundedtemp;
            if (anim != null) anim.SetBool(GroundedKey, grounded);
            
            if (grounded)
            {
                DetectGroundColor();
                SetColor(landParticles);
  
                //source.PlayOneShot(footsteps[Random.Range(0, footsteps.Length)]);
                if (moveParticles != null) moveParticles.Play();

               // landParticles.transform.localScale = Vector3.one * Mathf.InverseLerp(0, 40, impact);
                if (landParticles != null) landParticles.Play();
            }
            else
            {
                
                if (moveParticles != null) moveParticles.Stop();
            }
        }
 
       

    }
}
