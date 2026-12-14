using UnityEngine;

public class MenuScript : MonoBehaviour
{
    public RectTransform panelMenu;
    public bool menuOn = false;
    private void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            OpenMenu(menuOn);
        }
    }

    void OpenMenu(bool open)
    {
        open = !open;
        if (open)
        {
            Time.timeScale = 0f; //stops time
        }
        else
        {
            Time.timeScale = 1f; //continues time
        }
            
        panelMenu.gameObject.SetActive(open);
    }
}
