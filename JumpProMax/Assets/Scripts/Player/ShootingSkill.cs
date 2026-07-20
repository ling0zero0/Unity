using System;
using UnityEngine;

namespace Player
{
    public class ShootingSkill:MonoBehaviour,IPlayerSkill
    {
        public string Name => "Shooting";
        public bool IsUnlocked { get; set; }=false;
        public bool IsActive { get; set; }

        public GameObject bulletPrefab;
        public Transform muzzleTransform;
        public Camera camera;
        private SpriteRenderer sprite;
        
        [SerializeField] private float fireRate = 0.2f;
        private float fireCooldown;
        
        private PlayerMovement player;
        private Vector3 mousePosition;
        private Vector2 gunDirection;
        private Vector2 lastDirection = Vector2.right;  // 记录最后射击方向
        private void Start()
        {
           /* sprite = GetComponent<SpriteRenderer>();

            player = GetComponentInParent<PlayerMovement>();
            if (camera == null) camera = Camera.main;  
            
            Lock();*/
        }

        public void Initialize(PlayerMovement player)
        {
            sprite = GetComponent<SpriteRenderer>();

            //player = GetComponentInParent<PlayerMovement>();
            if (camera == null) camera = Camera.main;  
            
            Lock();
            
            this.player = player;
        }

        public void Update()
        {
            if (!IsUnlocked) return;

            // 处理冷却时间
            if (fireCooldown > 0)
                fireCooldown -= Time.deltaTime;

            UpdateRotation();
            
            //检测是否按下鼠标左键
            if (Input.GetMouseButton(0)&& fireCooldown <= 0)
            {
                IsActive = true;
                //播放音效
                AudioManager.Instance.PlaySound(SoundType.GunFire);

                Shoot();
                fireCooldown = fireRate; // 重置冷却
            }

            IsActive = false;
        }

        public void FixedUpdate()
        {
            
        }

        private void UpdateRotation()
        {
            if (camera == null) return;

            // 获取鼠标位置
            mousePosition = camera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0;  // 确保在2D平面上
            
            // 计算射击方向
            gunDirection = (mousePosition - transform.position).normalized;
            if (gunDirection != Vector2.zero)
                lastDirection = gunDirection;  // 保存最后有效方向

            var angle = Mathf.Atan2(gunDirection.y, gunDirection.x) * Mathf.Rad2Deg;//获取枪口角度
            transform.eulerAngles=new Vector3(0,0,angle);//设置枪口角度
           
           // HandlePlayerFlipping(lastDirection);

        }
        private void HandlePlayerFlipping(Vector2 direction)
        {
            if (!player) return;
            
            // 根据射击方向决定玩家朝向
            bool shouldFaceRight = direction.x <0;
            player.GetSpriterFlip=shouldFaceRight;  
        }

        private void Shoot()
        {
            if (muzzleTransform == null || BulletPool.Instance == null)
            {
                Debug.LogWarning("ShootingSkill is missing its muzzle or BulletPool.", this);
                return;
            }

            GameObject bulletObj = BulletPool.Instance.GetPool();
            if (!bulletObj) return;
            
            // 设置子弹位置和旋转
            bulletObj.transform.position = muzzleTransform.position;
            bulletObj.transform.rotation = muzzleTransform.rotation;

            // 初始化子弹
            if (bulletObj.TryGetComponent<Bullet>(out var bullet))
            {
                bullet.Initialize(lastDirection);
                
            }
            else
            {
                BulletPool.Instance.ReturnPool(bulletObj);  // 回收无效子弹
            }
            
        }
        public void Unlock()
        {
            IsUnlocked = true;
            gameObject.SetActive(true);
            if (sprite != null) sprite.enabled = true;
        }

        public void Lock()
        {
            IsUnlocked = false;
            if (sprite != null) sprite.enabled = false;
            gameObject.SetActive(false);
        }

        public void OnActivate()
        {

            IsActive = true;
            
        }

        public void OnDeactivate()
        {
            IsActive= false;

        }
        
    }
}
