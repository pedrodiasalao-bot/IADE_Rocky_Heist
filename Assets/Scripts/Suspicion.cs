using UnityEngine;

public class Suspicion : MonoBehaviour
{
    [SerializeField] private SuspicionData suspicionData;

    public bool chase = false;

    public InteractObj interact;

    public void OnTriggerEnter2D(Collider2D other) //checks the collision is happened
    {
        //Debug.Log("-----------HELLO-----------");
        if (other.CompareTag("Player")) //Guards light found player
        {
            if (interact.hiding) return; // if hiding can't see
            Debug.Log("Found you!");
            chase = true;

        }
    }

    public void OnTriggerStay2D(Collider2D other) //checks the collision is happening
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Hello");
            if (interact.hiding) return;
            suspicionData.RiseSuspicion();
        }
    }

    public void OnTriggerExit2D(Collider2D other) //checks the collision stopped happening
    {
        //Debug.Log("-----------BYE-----------");
        if (other.CompareTag("Player")) //Guards light found player
        {
            Debug.Log("Lost you!");
            chase = false;
        }
    }

    void Update()
    {
        //Debug.Log(suspicionMeter);
    }
}
