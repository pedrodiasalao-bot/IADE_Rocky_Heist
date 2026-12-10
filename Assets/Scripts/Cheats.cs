using UnityEngine;

public class Cheats : MonoBehaviour
{
    private bool collidersOn = false;
    private bool darknessOn = true;
    private bool invisibleOn = true;
    public bool ghostOn = false;

    private GameObject[] colliders;
    private GameObject darkness;
    private GameObject lightCollider;

    //SpriteRenderer spriteRenderer;

    void Start()
    {
        colliders = GameObject.FindGameObjectsWithTag("collider"); //find all colliders
        darkness = GameObject.FindGameObjectWithTag("Darkness"); //find the darkness
        lightCollider = GameObject.FindGameObjectWithTag("guardlight"); //find the darkness

        //interactFix.GetComponent<Collider2D>().enabled = false;
    }

    void Update()
    {
        //Turn On The visible Colliders
        if (Input.GetKeyDown(KeyCode.P))
        {
            ColliderSwitch();
        }
        else if (Input.GetKeyDown(KeyCode.L))
        {
            DarknessSwitch();
        }
        else if (Input.GetKeyDown(KeyCode.O))
        {
            InvisibleSwitch();
        }
        else if (Input.GetKeyDown(KeyCode.K))
        {
            Ghost();
        }
    }

    void ColliderSwitch()
    {
        if(collidersOn)
        {
            //it is on so turn it off
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].GetComponent<SpriteRenderer>().sortingLayerName = "Hide"; //get the layer and change it
                collidersOn = false;
            }

        }
        else if (!collidersOn)
        {
            //it is off so turn it on
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].GetComponent<SpriteRenderer>().sortingLayerName = "Colliders"; //get the layer and change it
                collidersOn = true;
            }
        }
    }

    void DarknessSwitch()
    {
        if (darknessOn)
        {
            //it is on so turn it off
            darkness.GetComponent<SpriteRenderer>().sortingLayerName = "Hide"; //get the layer and change it
            darknessOn = false;

        }
        else if (!darknessOn)
        {
            //it is off so turn it on
            darkness.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground"; //get the layer and change it
            darknessOn = true;
        }
    }

    void InvisibleSwitch()
    {
        if (invisibleOn)
        {
            //it is on so turn it off 


        }
        else if (!invisibleOn)
        {
            //it is off so turn it on
            
        }
    }
    void Ghost()
    {
        ghostOn = !ghostOn;
    }
}
