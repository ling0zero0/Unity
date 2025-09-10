using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;//加载场景

public class Finish : MonoBehaviour
{
    private AudioSource finishSound;
    private bool levelComplete = false;
    
    void Start()
    {
        finishSound  = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player" && !levelComplete)
        {
            finishSound.Play();
            levelComplete = true;//完成
            Invoke("Completelevel", 0.5f);
        }
    }

    private  void Completelevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

}
