using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LightQTE : MonoBehaviour
{
    //light going down
    private float maxTimerLight;
    private float timerLight;
    private int lightRadious;

    private int[] stage = {0, 1, 2, 3, 4};
    private int currentStage;
    private int amount;

    //QTE
    public bool canQTE = false;
    public bool inQTE = false;
    private float timerQTE;
    private float maxTimerQTE;

    [Header("QTE Panel")]
    public GameObject PrefabQTE; //the hit box prefab
    public RectTransform panelQTE; //the panel the qte spawn in

    void Start()
    {
        //Light Out
        maxTimerLight = 5;
        timerLight = maxTimerLight;
        lightRadious = 5;
        currentStage = 0;

        //QTE
        maxTimerQTE = 10f;
        timerQTE = maxTimerQTE;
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
        timerLight -= Time.deltaTime;

        if(timerLight <= 0) //every 5 seconds
        {
            //increase to next stage
            currentStage++;

            //if the current stage is higher than there are stages,
            //Ex: just letting the light go out too long.
            if (currentStage >= stage.Length)
                currentStage = stage.Length - 1;

            //Set the timer again 
            timerLight = maxTimerLight;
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
            SpawnLight();
        }
    }

    void SpawnLight()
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

        // Button click
        Button button = hitBox.GetComponent<Button>();

        button.onClick.AddListener(() => ClickQTE(hitBox));
        StartCoroutine(HitBoxTimer(hitBox));
    }

    IEnumerator HitBoxTimer(GameObject hitBox)
    {
        CanvasGroup canvasGroup = hitBox.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = hitBox.AddComponent<CanvasGroup>();

        // Check if hitbox still exists
        if (hitBox == null)
            yield break;

        float elapsedTime = 0f;

        // Fade over the next 5 seconds
        while (elapsedTime < maxTimerQTE)
        {
            elapsedTime += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / maxTimerQTE);

            yield return null;
        }

        canvasGroup.alpha = 0f;
    }

    void ClickQTE(GameObject hitbox)
    {
        AudioManager.instance.PlaySFX(AudioManager.instance.qteHitClip);
        Destroy(hitbox); //destroy it

        amount--; //reduce amount

        if (amount <= 0) //when all gone
        {
            //success
            panelQTE.gameObject.SetActive(false); //deactivate panel

            canQTE = false;
            inQTE = false;

            currentStage = 0; //get all the lightt back
            
            //reset timers
            timerLight = maxTimerLight;
            timerQTE = maxTimerQTE;
        }
    }

    void FailQTE()
    {
        //get out of qte
        inQTE = false;
        timerLight = maxTimerLight;
        canQTE = false;
        //reset timer
        timerQTE = maxTimerQTE;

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
