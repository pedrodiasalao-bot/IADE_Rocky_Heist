using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class PlayerBot : MonoBehaviour
{

    public Rigidbody2D rb;
    public Vector2 screenSize;

    public SuspicionData suspicionData;
    public float stepDistance = 0.5f; // How far the player steps everytime they press a key
    public float direction = 1f; // What direction they're facing (switch with S), 1 = FORWARDS || -1 = BACKWARDS
    public float stepCooldown = 0.5f; // Cooldown in-between steps

    public float jumpDuration = 1.39f;
    public float jumpDistance = 2f;
    public float jumpHeight = 4f;
    public float jumpCooldown = 3f;
    public float jumpCharge = 0.78f;
    // NOTE: I timed this to each frame of the ANIM_Jump animation
    public bool isJumping = false;
    public bool isLeaning = false;
    public bool isInQTE = false;
    
    private bool _nextIsD = false; // So the player can't continuously press one key and has to alternate.
    private float _nextStepTime = 0f;
    private float _nextJumpTime = 0f;
    private int _stepCounter = 0; // Counts the steps
    private int _targetSteps;
    // private string qtePrompt = ""; // Bootleg makeshift QTE visuals (prototype) REMOVED
    
    public Image qteKeyImage;
    public Sprite spKeyW;
    public Sprite spKeyS;
    public Sprite spKeyA;
    public Sprite spKeyD;

    private Animator _animator;

    //Check if player is hiding
    public InteractObj interact;

    //get arm
    private GameObject Arm;

    public Transform startWall; // instantiating the invisible wall, otherwise he'll pass through it



    //temporary
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacles") && !isInQTE)
        {
            StartCoroutine(TripRoutine());
            Debug.Log("Trip!!!");
        }

        TilemapCollider2D tilemapCollider = other.GetComponent<TilemapCollider2D>();

        if (tilemapCollider == null)
            return;

        Tilemap tilemap = tilemapCollider.GetComponent<Tilemap>();

        Vector3Int cellPosition = tilemap.WorldToCell(transform.position);

        TileBase tile = tilemap.GetTile(cellPosition);

        if (tile != null)
        {
            Debug.Log("Player touched tile: " + tile.name);
        }
    }




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        screenSize = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height));
        _animator = GetComponentInChildren<Animator>();

        _targetSteps = Random.Range(5, 11); // 
        
        if (qteKeyImage != null)
        {
            qteKeyImage.gameObject.SetActive(false);
        }


        //Arm
        Arm = GameObject.FindGameObjectWithTag("Arm");
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (interact.hiding) return; // if hiding can't move
        if (isJumping || isInQTE) return; // Does not allow the character to move if the player is jumping.
        if (isLeaning)
        {
            if (direction < 0 && Input.GetKeyDown(KeyCode.LeftArrow))
            {
                StopLeaning();
                _animator.SetTrigger("Counterbalance");
            }
            else if (direction > 0 && Input.GetKeyDown(KeyCode.RightArrow))
            {
                StopLeaning();
                _animator.SetTrigger("Counterbalance");
            }

            return; // Makes it so character can't move around when in this animation
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            if (isLeaning) return;
            if (isJumping) return;
            
            direction = -direction; // Switches direction upon pressing the key S
            transform.Rotate(0f, 180f, 0f); // Flips character sprite by 180 in the Y-Axis
        }

        if (Time.time < _nextStepTime) return; // If enough time hasn't passed yet, doesn't do anything

        if (Input.GetKeyDown(KeyCode.A) && !_nextIsD)
        {
            TakeStep();
            _animator.SetTrigger("LeftStep");
            _nextIsD = true; // Prepares D as the next key to be pressed.
        }else if (Input.GetKeyDown(KeyCode.A) && _nextIsD)
        {
            StartCoroutine(QTERoutine());
            return;
        }
        
        else if (Input.GetKeyDown(KeyCode.D) && _nextIsD)
        {
            TakeStep();
            _animator.SetTrigger("RightStep");
            _nextIsD = false; // Prepares D as the next key to be pressed.
        }
        else if (Input.GetKeyDown(KeyCode.D) &&!_nextIsD)
        {
            StartCoroutine(QTERoutine());
            return;
        }
        
        else if (Input.GetKeyDown(KeyCode.W) && Time.time >= _nextJumpTime)
        {
            StartCoroutine(JumpRoutine()); // Player is forced to wait for this to end in order to move
            return;

        }


    }


    void TakeStep()
    {
        Vector2 newPos = rb.position + new Vector2(direction * stepDistance, 0f); 
        AudioManager.instance.PlayStep();

        if (startWall != null && newPos.x < startWall.position.x) 
        {
            newPos.x = startWall.position.x; 
        }

        rb.position = newPos; 
        _nextStepTime = Time.time + stepCooldown;
        _stepCounter++;

        if (_stepCounter >= _targetSteps)
        {
            isLeaning = true;
            _animator.SetTrigger("Lean");
            AudioManager.instance.PlaySFX(AudioManager.instance.sweatClip);
        }
    }

    void StopLeaning()
    {
        isLeaning = false; // Returns to normal
        _stepCounter = 0; // Resets step counter so it restarts
        _targetSteps = GetNewTargetSteps(); // Randomizes the steps required again
        if (_animator != null) _animator.Play("ANIM_Idle");
    }

    int GetNewTargetSteps()
    {
        int newTarget; // Gets a new random number
        do
        {
            newTarget = Random.Range(5, 11); // Same thing as in the start function, randomizes the number
        } while (newTarget == _targetSteps);
        
        return newTarget;
    }

    private IEnumerator JumpRoutine()
    {
        isJumping = true;
        

        if (_animator != null)
        {
            _animator.SetTrigger("Jump"); // Makes the player jump (placed here instead of in the IF W Press due to cooldown issues)
        }
        
        yield return new WaitForSeconds(jumpCharge); // Waits for the charge animation to be done before jumping
        AudioManager.instance.PlaySFX(AudioManager.instance.jumpClip);
        Vector2 startPos = rb.position; // Starts where the model is at
        Vector2 targetPos = startPos + new Vector2(direction * jumpDistance, 0f); // Target location is the start position + the jump in the current direction (negative or positive)

        if (startWall != null && targetPos.x < startWall.position.x) 
        {
            targetPos.x = startWall.position.x;
        }
        
        float elapsedTime = 0f;
        
        // NOTE: Used AI to help with math and vectors
        while (elapsedTime < jumpDuration)
        {
            elapsedTime += Time.deltaTime;
            
            float t = Mathf.Clamp01(elapsedTime / jumpDuration);
            
            float currentX = Mathf.Lerp(startPos.x, targetPos.x, t);

            float arcOffset = 4f * jumpHeight * t * (1f - t);
            float currentY = Mathf.Lerp(startPos.y, targetPos.y, t) + arcOffset;
            
            rb.MovePosition(new Vector2(currentX, currentY));
            yield return null;
        }

        rb.MovePosition(targetPos);
        AudioManager.instance.PlaySFX(AudioManager.instance.landClip);
        yield return StartCoroutine(QTERoutine());

        _nextJumpTime = Time.time + jumpCooldown;
        isJumping = false;
    
}

private IEnumerator QTERoutine()
{
    isInQTE = true;
    KeyCode[] movementKeys = { KeyCode.W, KeyCode.S, KeyCode.A, KeyCode.D }; // The different options for the QTE
    if (_animator != null) _animator.Play("ANIM_Lean");

    yield return null;
    
    for (int i = 0; i < 4; i++) // The 4 QTE key segment order
    {
        KeyCode requiredKey = movementKeys[Random.Range(0, movementKeys.Length)]; // Randomize the sequence of the arrow keys required
        ShowRandomQTEKey(requiredKey);

        float timer = 2.0f; // Adjustable (seconds required to press each key)
        bool correct = false; // Unless completed, then it will turn true

        while (timer > 0)
        {
            timer -= Time.deltaTime;
                
            if (Input.GetKeyDown(requiredKey))
            {
                AudioManager.instance.PlayStep();
                correct = true;
                qteKeyImage.gameObject.SetActive(false); //
                break;
            }
            else if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S) ||
                     Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
            {
                break; // If they pressed the wrong one, returns as nothing, making the bool correct stay as false
            }

            yield return null;
        }

        if (!correct) // If the timer runs out or the player pressed the wrong button
        {
            qteKeyImage.gameObject.SetActive(false);
            if (_animator != null) _animator.Play("ANIM_Fall");
            
            suspicionData.TripSuspicion();
            if (GoblinBanter.instance != null) GoblinBanter.instance.SayTrip();

            Arm.SetActive(false);

            yield return new WaitForSeconds(1.9f); // Timed for the fall animation to end
            
            if (_animator != null) _animator.Play("ANIM_Idle"); // Redundant but just in case stuff breaks
            isInQTE = false;

            Arm.SetActive(true);

            yield break; // Stops the QTE entirely
        }

        yield return new WaitForSeconds(0.1f);
    }
    
    if (GoblinBanter.instance != null) GoblinBanter.instance.SayJumpPass();
    qteKeyImage.gameObject.SetActive(false);
    if (_animator != null) _animator.Play("ANIM_Idle");
    isInQTE = false;
    yield break;
}

/*void OnGUI() // PROTOTYPE ONLY (just so the player can see the text on screen for now)
{
    if (!string.IsNullOrEmpty(qtePrompt))
    {
        GUI.skin.label.fontSize = 32;
        GUI.Label(new Rect(Screen.width / 2f - 100, 100, 300, 60), qtePrompt);
    }
}*/ 

void ShowRandomQTEKey(KeyCode key)
{
    if (key == KeyCode.W) qteKeyImage.sprite = spKeyW;
    else if (key == KeyCode.S) qteKeyImage.sprite = spKeyS;
    else if (key == KeyCode.A) qteKeyImage.sprite = spKeyA;
    else if (key == KeyCode.D) qteKeyImage.sprite = spKeyD;

    // Move the UI Image to a random spot (adjust numbers to fit your Canvas size)
    float randomX = Random.Range(-300f, 300f);
    float randomY = Random.Range(-150f, 150f);
    qteKeyImage.rectTransform.anchoredPosition = new Vector2(randomX, randomY);

    qteKeyImage.gameObject.SetActive(true);
}

private IEnumerator TripRoutine()
{
    isInQTE = true; // Locks movement while falling 
    if (_animator != null) _animator.Play("ANIM_Fall");

    suspicionData.TripSuspicion();
    if (GoblinBanter.instance != null) GoblinBanter.instance.SayTrip();

    Arm.SetActive(false);

    yield return new WaitForSeconds(1.9f);

    Debug.Log("Trip!!!");
    if (_animator != null) _animator.Play("ANIM_Idle");
    isInQTE = false;

    Arm.SetActive(true);
    }

}




