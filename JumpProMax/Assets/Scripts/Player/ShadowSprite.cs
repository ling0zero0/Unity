using UnityEngine;

namespace Player
{
    public class ShadowSprite : MonoBehaviour
    {
        private Transform player;

        private SpriteRenderer thisSprite;//当前阴影图像
        private SpriteRenderer playerSprite;//玩家图像

        private Color color;

        [Header("时间控制参数")]
        public float activeTime;//显示时间
        public float activeStart;//激活时间

        [Header("不透明度控制")]
        private float alpha;
        public float alphaSet;//初始值
        public float alphaMultiplier;

        private void OnEnable()
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
            thisSprite = GetComponent<SpriteRenderer>();
            playerSprite = player.GetComponent<SpriteRenderer>();

            alpha = alphaSet;

            thisSprite.sprite = playerSprite.sprite;
            thisSprite.flipX = playerSprite.flipX;

            transform.position = player.position;
            //transform.position = player.position + Random.insideUnitSphere * 0.1f;
            transform.localScale = player.localScale;   
            transform.rotation = player.rotation;

            activeStart = Time.time;//
        }

        void Update()
        {
        
            alpha *= alphaMultiplier;//透明度递减

            color = new Color(0.97f, 0.61f, 0.75f, alpha);//Color(1,1,1,1)代表100%显示各通道颜色，

            thisSprite.color = color;

            if (Time.time >= activeStart + activeTime)
            {
                //返回对象池
                ShadowPool.instance.ReturnPool(this.gameObject);
            }
        }
    }
}

