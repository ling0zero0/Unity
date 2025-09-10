using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    
    public class ShadowPool : MonoBehaviour
    {
        public static ShadowPool instance;//单例

        public GameObject shadowPrefab;

        public int shadowCount;

        private Queue<GameObject> availableObiects = new Queue<GameObject>();
        private void Awake()
        {
            instance = this;
            //初始化对象池
            FillPool();
        }

        public void FillPool()
        {
            for (int i = 0; i < shadowCount; i++)
            {
                var newShadow = Instantiate(shadowPrefab);
                newShadow.transform.SetParent(transform);//换一种高效办法
                //newShadow.SetActive(false);
                //取消启用,返回对象池
                ReturnPool(newShadow);

            }
        }
        public void ReturnPool(GameObject gameObject)
        {
            gameObject.SetActive(false);
            availableObiects.Enqueue(gameObject);

        }

        public GameObject GetFormPool()
        {
            if (availableObiects.Count == 0)
            {
                FillPool();
            }
            var outShadow = availableObiects.Dequeue();
            outShadow.SetActive(true);
            return outShadow;


        }

    }

    
}

