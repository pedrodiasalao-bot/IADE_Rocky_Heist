using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    void Catch()
    {
        Debug.Log("Caught you!");
        SceneManager.LoadScene("Project");
    }

    public void OnTriggerEnter2D(Collider2D other) //checks the collision is happened
    {
        //Debug.Log("-----------HELLO-----------");
        if (other.CompareTag("Player")) //Guards light found player
        {
            //if (interact.hiding) return; // if hiding can't see
            Catch();
        }
    }
}
