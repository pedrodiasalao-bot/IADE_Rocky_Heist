using UnityEngine;
using UnityEngine.SceneManagement;

public class StoneCrown : MonoBehaviour
{
    public string mainMenuScene = "StartMenu"; 

    private void OnMouseDown()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}
