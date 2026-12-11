using UnityEngine;

public class GuardAI : MonoBehaviour
{
    //The state machine
    public enum GuardState
    {
        Patrol, //regular patrol
        HighPatrol, //patrol speeds up with high suspicion
        Chase, //when player is spotted enter chase
        Recover, //when guard loses sight of player
    }

    private GuardState currentState;

    //-----------------------------------------------//

    //Suspicion
    [SerializeField] private SuspicionData suspicionData;

    [Header("Speeds: ")]
    //The speeds based on suspicion
    [SerializeField] private int speedReg = 1;
    [SerializeField] private int speedHigh = 2;
    [SerializeField] private int speedChase = 3;

    //direction
    private Vector2 currentTarget;
    private float directionX;


    [Header("Patrol: ")]
    //get the points from the inspector window
    [SerializeField] private int pathDist = 15;

    private Vector2 startPoint;
    private Vector2 left;
    private Vector2 right;

    //The position the guard is moving towards
    private Vector2 patrolTarget;

    private float dist = 0.2f;

    [Header("Chase: ")]
    
    //to locate the player
    public Rigidbody2D Player;
    private Vector2 playerLoc;

    public bool chase; //whether the guard is chasing 

    //-----------------------------------------------//


    void Start()
    {
        Debug.Log(suspicionData.suspicionMeter); //---------------------------------------------Why?!!!!!

        //Set starting state
        currentState = GuardState.Patrol;

        //set the starting point
        startPoint = new Vector2(transform.position.x, transform.position.y);
        //Set the patrol points
        left = new Vector2(transform.position.x - pathDist, transform.position.y);
        right = new Vector2(transform.position.x + pathDist, transform.position.y);

        //Set starting target
        patrolTarget = left;
    }
    void Update()
    {
        chase = transform.GetChild(0).GetComponent<Suspicion>().chase; //whether can chase

        switch (currentState)
        {
            case GuardState.Patrol:
                Patrol(speedReg);
                break;

            case GuardState.HighPatrol:
                Patrol(speedHigh);
                break;

            case GuardState.Chase:
                Chase();
                break;
            case GuardState.Recover:
                Recover();
                break;
        }

        //Switch direction it is facing
        directionX = currentTarget.x - transform.position.x;
        Vector3 scale = transform.localScale;

        if (directionX > 0.01f)
        {
            scale.x = -Mathf.Abs(scale.x);  // Always positive (Right)
        }
        else if (directionX < -0.01f)
        {
            scale.x = Mathf.Abs(scale.x);  // Always positive (Left)
        }

        transform.localScale = scale;

    }

    void ChangeState(GuardState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
    }

    void SwitchPatrolTarget(Vector2 newTarget)
    {
        patrolTarget = newTarget;
        //transform.Rotate(0f, 180f, 0f);
    }

    void Patrol(int speed)
    {
        //if suspicion is high then switch to high patrol
        if (suspicionData.suspicionMeter >= suspicionData.highSuspicion)
        {
            ChangeState(GuardState.HighPatrol);
        }
        else
        {
            ChangeState(GuardState.Patrol);
        }

        // Move towards the target position
        transform.position = Vector2.MoveTowards(transform.position, patrolTarget, speed * Time.deltaTime);

        if(Vector2.Distance(transform.position, left) < dist){
            SwitchPatrolTarget(right);
        }
        else if(Vector2.Distance(transform.position, right) < dist){
            SwitchPatrolTarget(left);
        }

        currentTarget = patrolTarget; //for the flip


        //Start chase
        if (chase)
            ChangeState(GuardState.Chase);
    }

    void Chase()
    {
        //find players position 
        playerLoc = new Vector2 (Player.position.x, transform.position.y);
        currentTarget = playerLoc;

        // Move towards the player
        transform.position = Vector2.MoveTowards(transform.position, playerLoc, speedChase * Time.deltaTime);

        if (!chase)
            ChangeState(GuardState.Recover);
    }

    void Recover()
    {
        currentTarget = startPoint;
        transform.position = Vector2.MoveTowards(transform.position, startPoint, speedReg * Time.deltaTime);
        if (Vector2.Distance(transform.position, startPoint) < dist)
        {
            ChangeState(GuardState.Patrol);
        }
    }

    void Catch()
    {
        Debug.Log("Caught you!");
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
