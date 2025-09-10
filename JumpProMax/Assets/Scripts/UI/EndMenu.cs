using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class EndMenu : MonoBehaviour
{
    public void ReloadGame()

    {//重新加载游戏
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex -3);
    }
    public void Quit()//退出游戏
    {
        Application.Quit();
    }
}
