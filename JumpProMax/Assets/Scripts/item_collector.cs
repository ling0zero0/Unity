using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AllControl;
using UnityEngine.SceneManagement;

public class item_collector : MonoBehaviour
{
    /*[SerializeField] private Text cherriesText;

    private void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Cherry"))
        {
            AudioManager.Instance.PlaySound(SoundType.CollectFruit);
            Destroy(collision.gameObject);
            GameManager.Instance.AddScore(1);
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        cherriesText.text = $"Cherries: {GameManager.Instance.Score}";
    }*/

        public Image image;
        public Text cherryCountText;
        private int Amount = 0;

        private void Start()
        {
            Amount = 0;
            image.gameObject.SetActive(image);
            UpdateUI();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Cherry"))
            {
                AudioManager.Instance.PlaySound(SoundType.CollectFruit);
                Amount++;
                Destroy(collision.gameObject);
                UpdateUI();
            }
        }
        private void UpdateUI()
        {
            // 更新文本显示数量
            cherryCountText.text = Amount.ToString();
        }
    
}