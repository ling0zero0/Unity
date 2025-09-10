using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;//加载场景

public class MenuList : MonoBehaviour
{
    public GameObject menuList;// 菜单列表
    public GameObject uiList;// 菜单列表  
    private bool menuKeys=false;//  是否开启菜单按键
    private bool uiKeys=false;//  是否开启技能按键
    
    [SerializeField] private AudioSource bgmSound;//  背景音乐

    void Start()
    {
        
    }
    
    void Update()
    {
        HandleMenuToggle(KeyCode.Escape, ref menuKeys, menuList);
        HandleMenuToggle(KeyCode.Tab, ref uiKeys, uiList);
        
    }
    // 通用方法：处理菜单的显示/隐藏逻辑
    private void HandleMenuToggle(KeyCode key, ref bool isOpen, GameObject panel)
    {
        if (Input.GetKeyDown(key))
        {
            isOpen = !isOpen;
            panel.SetActive(isOpen);
            
            // 暂停/恢复游戏和音乐
            Time.timeScale = isOpen ? 0 : 1;
            if (isOpen)
            {
                bgmSound.Pause();
            }
            else
            {
                bgmSound.Play();
            }
        }
    }

    public void Return()//返回游戏
    {
        menuList.SetActive(false);
        menuKeys = true;
        Time.timeScale = 1;
        bgmSound.Play();
    }
    public void Restart()//重新开始
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }
    public void Quit()//退出游戏
    {
        Application.Quit();
    }
    
    
}
