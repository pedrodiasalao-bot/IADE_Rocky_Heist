using UnityEngine;
using UnityEngine.UIElements;


public class InteractObj : MonoBehaviour
{
    //get gameObject
    private GameObject Body;
    private GameObject Arm;
    private GameObject Light;
    private LightQTE lightScript;
    private PlayerBot playerBot;

    private Vector3 hidingSpotPosition;

    //public Rigidbody2D Body;

    public float bodyY;

    //triggers
    private bool triggerLever = false;
    private bool triggerHide = false;

    //states
    public bool hiding = false;

    void Start()
    {
        Body = GameObject.FindGameObjectWithTag("Player");
        Arm = GameObject.FindGameObjectWithTag("Arm");
        Light = GameObject.FindGameObjectWithTag("PlayerLight");
        lightScript = Light.GetComponent<LightQTE>();
        playerBot = Body.GetComponent<PlayerBot>();

        bodyY = Body.GetComponent<Rigidbody2D>().position.y; //get the starting y to reset when out of hiding
    }
    private void Update()
    {
        //when collision is happening and click the mouse this will happen
        if (triggerLever && Input.GetMouseButtonDown(0))
        {
            PullLever();
        }

        if (triggerHide && Input.GetMouseButtonDown(0))
        {
            if (lightScript.inQTE|| playerBot.isJumping || playerBot.isLeaning) //if in qte cannot hide
                return;

            Hide(Body);
        }
    }


    public void OnTriggerEnter2D(Collider2D other) //checks the collision is happening
    {
        if (other.CompareTag("Objects"))
        {
            triggerLever = true;
        }

        if (other.CompareTag("HidingSpots"))
        {
            triggerHide = true;
            hidingSpotPosition = other.transform.position;
        }


    }

    public void OnTriggerExit2D(Collider2D other) //checks the collision stopped happening
    {
        //Debug.Log("-----------BYE-----------");
        if (other.CompareTag("Objects"))
        {
            triggerLever = false;
        }

        if (other.CompareTag("HidingSpots"))
        {

            triggerHide = false;

        }
    }

    public void PullLever() //pull the lever and this happens
    {
        Debug.Log("Pull the lever, Krunk!");
    }

    public void Hide(GameObject Body) //hides the body behind it
    {
        if (!hiding) //if not hiding then can hide
        {
            Debug.Log("HIDE!!!");
            hiding = true;
            Body.GetComponent<Collider2D>().enabled = false;
            Body.GetComponent<SpriteRenderer>().sortingLayerName = "Hide";
            Arm.GetComponent<SpriteRenderer>().sortingLayerName = "Hide";
            Light.GetComponent<SpriteMask>().enabled = false;
        }
        else
        {
            Body.GetComponent<Rigidbody2D>().position = new Vector2(hidingSpotPosition.x, bodyY);
            hiding = false;
            Body.GetComponent<Collider2D>().enabled = true;
            Body.GetComponent<SpriteRenderer>().sortingLayerName = "Player";
            Arm.GetComponent<SpriteRenderer>().sortingLayerName = "Player";
            Light.GetComponent<SpriteMask>().enabled = true;
        }

    }
}
