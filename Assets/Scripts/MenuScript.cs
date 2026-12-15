using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    public RectTransform panelMenu;
    public bool menuOn = false;
    public string mainMenuScene = "StartMenu";
    
    private void Start()
    {
        Resume();
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) 
            if (menuOn) Resume();
            else Pause();
    }
    
    public void Pause()
    {
        menuOn = true;
        Time.timeScale = 0f;
        panelMenu.gameObject.SetActive(true);
    }
    public void Resume()
    {
        menuOn = false;
        Time.timeScale = 1f;
        panelMenu.gameObject.SetActive(false);
    }

    public void QuitToMenu() 
    {
        Time.timeScale = 1f; // Unfreezes the game before leaving
        SceneManager.LoadScene(mainMenuScene);
    }
    
    }



