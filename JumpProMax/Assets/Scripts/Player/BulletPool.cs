using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class BulletPool : MonoBehaviour
    {
        public static BulletPool Instance{ get;  private set; }
        
        public GameObject bulletPrefab;
        public int initialPoolSize = 10;
        public int maxPoolSize = 100; // 防止无限扩展
        
        private Queue<GameObject> availableBullets = new Queue<GameObject>();

        
        private void Awake()
        {

            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            //DontDestroyOnLoad(gameObject); // 如果需要跨场景
            
            FillPool();
        }

        private void FillPool()
        {
            if (bulletPrefab == null)
            {
                Debug.LogError("BulletPool: Missing bullet prefab!");
                return;
            }
            
            for (int i = 0; i < initialPoolSize; i++)
            {
                CreateNewBullet();
            }
            
        }
        private GameObject CreateNewBullet()
        {
            if (availableBullets.Count >= maxPoolSize)
            {
                Debug.LogWarning("BulletPool: Max pool size reached!");
                return null;
            }
            // 创建新子弹 将子弹池设置为父级
            GameObject bullet = Instantiate(bulletPrefab,transform);
            bullet.SetActive(false);

            availableBullets.Enqueue(bullet);
            return bullet;
        }

        
        public GameObject GetPool()
        {
            // 优先从可用队列获取
            if (availableBullets.Count > 0)
            {
                GameObject bullet = availableBullets.Dequeue();
                bullet.SetActive(true);
                return bullet;
            }
            
            // 没有可用子弹时创建新子弹
            return CreateNewBullet();
        }

        public void ReturnPool(GameObject bullet)
        {
            if (!bullet ) return;

            // 重置子弹状态
            bullet.SetActive(false);
            bullet.transform.position = Vector3.zero;
            bullet.transform.SetParent(transform);
            bullet.transform.rotation = Quaternion.identity;
            
            if (bullet.TryGetComponent<Rigidbody2D>(out var rb))
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
            
            availableBullets.Enqueue(bullet);
        }
        
        // 清空池（场景切换时调用）
        public void ClearPool()
        {
            foreach (var bullet in availableBullets)
            {
                if (bullet != null) Destroy(bullet);
            }
            
            availableBullets.Clear();
        }
        
    }
}
