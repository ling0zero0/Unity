using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuList : MonoBehaviour
{
    public GameObject menuList;
    public GameObject uiList;
    private bool menuOpen;
    private bool uiOpen;
    private bool bgmPausedByMenu;
    
    [SerializeField] private AudioSource bgmSound;

    private void Start()
    {
        menuOpen = menuList != null && menuList.activeSelf;
        uiOpen = uiList != null && uiList.activeSelf;
        ApplyPauseState();
    }
    
    private void Update()
    {
        HandleMenuToggle(KeyCode.Escape, ref menuOpen, menuList);
        HandleMenuToggle(KeyCode.Tab, ref uiOpen, uiList);
    }

    private void HandleMenuToggle(KeyCode key, ref bool isOpen, GameObject panel)
    {
        if (!Input.GetKeyDown(key) || panel == null) return;

        isOpen = !isOpen;
        panel.SetActive(isOpen);
        ApplyPauseState();
    }

    private void ApplyPauseState()
    {
        bool shouldPause = menuOpen || uiOpen;
        Time.timeScale = shouldPause ? 0f : 1f;

        if (bgmSound == null || !bgmSound.isActiveAndEnabled) return;

        if (shouldPause && !bgmPausedByMenu && bgmSound.isPlaying)
        {
            bgmSound.Pause();
            bgmPausedByMenu = true;
        }
        else if (!shouldPause && bgmPausedByMenu)
        {
            bgmSound.UnPause();
            bgmPausedByMenu = false;
        }
    }

    public void Return()
    {
        menuOpen = false;
        if (menuList != null) menuList.SetActive(false);
        ApplyPauseState();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
