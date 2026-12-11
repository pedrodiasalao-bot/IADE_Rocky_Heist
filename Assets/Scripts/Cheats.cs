using UnityEngine;

public class Cheats : MonoBehaviour
{
    [SerializeField] private CheatData cheatData;


    private GameObject[] colliders;
    private GameObject darkness;
    private GameObject mask;
    private GameObject lightCollider;
    private GameObject ghost;

    //SpriteRenderer spriteRenderer;

    void Start()
    {
        cheatData.ResetCheats();
        
        //find all colliders
        colliders = GameObject.FindGameObjectsWithTag("collider");

        //find the darkness
        darkness = GameObject.FindGameObjectWithTag("Darkness");
        mask = GameObject.FindGameObjectWithTag("Mask");
        mask.GetComponent<SpriteMask>().enabled = false;

        //find the light
        lightCollider = GameObject.FindGameObjectWithTag("guardlight");

        //find the light
        ghost = GameObject.FindGameObjectWithTag("Ghost"); 
    }

    void Update()
    {
        //Cheat Controls
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.C))
        {
            cheatData.Switch(ref cheatData.cheatsOn);
        }

        if (!cheatData.cheatsOn)
            return;


        if (Input.GetKeyDown(KeyCode.P)) //turn on visible colliders
        {
            cheatData.Switch(ref cheatData.collidersOn);
            Collider(cheatData.collidersOn);
        }
        else if (Input.GetKeyDown(KeyCode.L)) //turn off dark filter
        {
            cheatData.Switch(ref cheatData.darknessOn);
            Darkness(cheatData.darknessOn);
        }
        else if (Input.GetKeyDown(KeyCode.O)) //turn on invisible for player
        {
            cheatData.Switch(ref cheatData.invisibleOn);
            Invisible(cheatData.invisibleOn);
        }
        else if (Input.GetKeyDown(KeyCode.K)) //become a ghost
        {
            cheatData.Switch(ref cheatData.ghostOn);
            Ghost(cheatData.ghostOn);
        }
    }

    void Collider(bool collider)
    {
        if(collider)
        {
            //it is on so turn it off
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].GetComponent<SpriteRenderer>().sortingLayerName = "Colliders"; //get the layer and change it
            }

        }
        else if (!collider)
        {
            //it is off so turn it on
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].GetComponent<SpriteRenderer>().sortingLayerName = "Hide"; //get the layer and change it
            }
        }
    }

    void Darkness(bool dark)
    {
        if (dark)
        {
            //it is on so turn it off
            darkness.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
            mask.GetComponent<SpriteMask>().enabled = false;

        }
        else if (!dark)
        {
            //it is off so turn it on
            darkness.GetComponent<SpriteRenderer>().sortingLayerName = "Hide";
            mask.GetComponent<SpriteMask>().enabled = true;
        }
    }

    void Invisible(bool invisible)
    {
        if (invisible)
        {
            //it is on so turn it off 
        }
        else if (!invisible)
        {
            //it is off so turn it on
        }
    }
    void Ghost(bool ghostOn)
    {
        if (ghostOn)
        {
            //it is on so turn it off 
            ghost.GetComponent<SpriteRenderer>().sortingLayerName = "Player"; //get the layer and change it
        }
        else if (!ghostOn)
        {
            //it is off so turn it on
            ghost.GetComponent<SpriteRenderer>().sortingLayerName = "Hide"; //get the layer and change it
        }
    }
}
