
using UnityEngine;
using UnityEngine.UI;

public class LightQTE : MonoBehaviour
{
    //light going down
    private float maxTimer;
    private float timer;
    private int lightRadious;

    private int[] stage = {0, 1, 2, 3, 4};
    private int currentStage;
    private int amount;

    //QTE
    public bool canQTE = false;
    public bool inQTE = false;
    private float timerQTE;

    [Header("QTE Panel")]
    public GameObject PrefabQTE;
    public RectTransform panelQTE;

    void Start()
    {
        //Light Out
        maxTimer = 5;
        timer = maxTimer;
        lightRadious = 5;
        currentStage = 0;

        //QTE
        timerQTE = 10;
    }

    void Update()
    {
        //if lost light and not in the QTE can enter it by right clicking
        if (canQTE && !inQTE && Input.GetMouseButtonDown(1))
        {
            QuickTimeEvent();
        }

        // QTE timer
        if (inQTE)
        {
            timerQTE -= Time.deltaTime;

            if (timerQTE <= 0)
            {
                FailQTE();
            }
        }

        if (!inQTE)
        {
            LightOut(); //Start the light going down, everytime the timer hits 0 go up a stage
        }
    }

    void LightOut()
    {
        //Timer
        timer -= Time.deltaTime;

        if(timer <= 0) //every 5 seconds
        {
            //increase to next stage
            currentStage++;

            //if the current stage is higher than there are stages,
            //Ex: just letting the light go out too long.
            if (currentStage >= stage.Length)
                currentStage = stage.Length - 1;

            //Set the timer again 
            timer = maxTimer;
        }

        //The light going out
        transform.localScale = new Vector3(lightRadious - currentStage, lightRadious - currentStage, 1);

        if (currentStage > 0)
            canQTE = true;
    }

    void QuickTimeEvent() //Enter the QTE
    {
        inQTE = true; //in the QTE

        //set the total time for the QTE
        timerQTE = 10;
        timerQTE -= Time.deltaTime;

        //set the amount of hitboxes to spawn
        amount = currentStage + 1;

        //using the canvas 
        panelQTE.gameObject.SetActive(true);

        //spawn the correct amount of items
        for (int i = 0; i < amount; i++)
        {
            SpawnItem();
        }
    }

    void SpawnItem()
    {
        //spawn hit box inside panel
        GameObject hitBox = Instantiate(PrefabQTE, panelQTE);

        //get position for the hitbox
        RectTransform rect = hitBox.GetComponent<RectTransform>();

        //find random positions for the QTE hitboxes
        //calculate the screen and panel
        float Width = panelQTE.rect.width/2;
        float Height = panelQTE.rect.height/2;
        //find the a random point in that range
        float randomX = Random.Range(-Width, Width);
        float randomY = Random.Range(-Height, Height);
        //put in position
        rect.anchoredPosition = new Vector2(randomX, randomY);

        Debug.Log(gameObject.name + " - " + rect.anchoredPosition);
        Debug.Log("W - " + Width + "| H - " + Height);
        Debug.Log("X - " + randomX + "| Y - " + randomY);
        

        // Button click
        Button button = hitBox.GetComponent<Button>();

        button.onClick.AddListener(() => ClickQTE(hitBox));
    }

    void ClickQTE(GameObject hitbox)
    {
        Destroy(hitbox); // destroy it

        amount--; // reduce amount

        if (amount <= 0) //when all gone
        {
            // Success
            inQTE = false;

            panelQTE.gameObject.SetActive(false);

            timer = maxTimer;
            currentStage = 0;
            canQTE = false;

            timerQTE = 10;
        }
    }

    void FailQTE()
    {
        //get out of qte
        inQTE = false;
        timer = maxTimer;
        canQTE = false;
        //reset timer
        timerQTE = 10;

        //increase darkness
        currentStage++;

        // Remove all hitboxes by destroying all the children in panel
        foreach (Transform child in panelQTE)
        {
            Destroy(child.gameObject);
        }

        panelQTE.gameObject.SetActive(false); //deactivate panel
    }
}
