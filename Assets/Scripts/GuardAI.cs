using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LowLevel;

public class GuardAI : MonoBehaviour
{
    //The state machine
    public enum GuardState
    {
        Patrol, //regular patrol
        HighPatrol, //patrol speeds up with high suspicion
        Chase, //when player is spotted enter chase

        Recover,
    }

    private GuardState currentState;

    //-----------------------------------------------//

    //Suspicion
    [SerializeField] private SuspicionData suspicionData;

    [Header("Speeds: ")]
    //The speeds based on suspicion
    [SerializeField] private int speedReg = 3;
    [SerializeField] private int speedHigh = 5;
    [SerializeField] private int speedChase = 6;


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

    //private float getAwayDist = 2f;
    public bool chase; //whether the guard is chasing 

    //-----------------------------------------------//


    void Start()
    {
        Debug.Log(suspicionData.suspicionMeter);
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


        chase = transform.GetChild(0).GetComponent<Suspicion>().chase; //whether can chase
        if (chase)
        {
            ChangeState(GuardState.Chase);
        }
            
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
        transform.Rotate(0f, 180f, 0f);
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
    }
    void Chase()
    {
        //find players position 
        playerLoc = new Vector2 (Player.position.x, transform.position.y);

        // Move towards the player
        transform.position = Vector2.MoveTowards(transform.position, playerLoc, speedChase * Time.deltaTime);

        if (!chase)
        {
            ChangeState(GuardState.Recover);
        }
    }

    void Recover()
    {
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




    //    public enum GuardState
    //    {
    //        Patrol,
    //        HighPatrol,
    //        Chase,
    //        Catch
    //    }

    //    public GuardState currentState;

    //    public Rigidbody2D PlayerBot;

    //    //Speeds
    //    public float speed;

    //    //The speeds based on suspicion
    //    private float speedReg = 3;
    //    private float speedHigh = 5;
    //    private float speedChase = 6;

    //    //Patrol Points
    //    public Transform leftPoint;
    //    public Transform rightPoint;

    //    private Vector2 leftPosition;
    //    private Vector2 rightPosition;

    //    private int currentDirection;
    //    private int goingLeft = 0;
    //    private int goingRight = 1;



    //    public float dist = 0.2f; //The distance to the point


    //    //Suspicion
    //    public double sus; //the suspicion meter


    //    public bool chase; //whether the guard is chasing 
    //    public bool invisible; //whether the player is invisible 




    //    //private Vector2 A, B; //The points the guard walks to
    //    private Vector2 playerLoc; //Where the player is
    //    private float x; //Where the player is
    //    private Vector2 oldP, newP;

    //    public float path = 5; //The distance the guard travels each way

    //    private Vector2 newPos;

    //    void Start()
    //    {
    //        currentState = GuardState.Patrol;

    //        //Set the points
    //        leftPosition = leftPoint.position;
    //        rightPosition = rightPoint.position;

    //        currentDirection = goingRight;

    //        //Set the points old
    //        //A = new Vector2(transform.position.x - path, transform.position.y);
    //        //B = new Vector2(transform.position.x + path, transform.position.y);

    //        //Debug.Log(PlayerBot.position);
    //    }

    //    void Update()
    //    {
    //        sus = transform.GetChild(0).GetComponent<Suspicion>().suspicionMeter;
    //        chase = transform.GetChild(0).GetComponent<Suspicion>().chase;

    //        Debug.Log(gameObject.name + " - " + sus);

    //        switch (currentState)
    //        {
    //            case GuardState.Patrol:
    //                //Patrol();
    //                Patrol(speedReg);
    //                break;

    //            case GuardState.HighPatrol:
    //                //Patrol();
    //                Patrol(speedHigh);
    //                break;

    //            case GuardState.Chase:
    //                Chase(speedChase);
    //                break;
    //        }


    //        //if (chase == false)
    //        //{
    //        //    if (sus > 50) //if suspicion high the guard will speed up
    //        //    {
    //        //        Wander(speedHigh);
    //        //    }
    //        //    else
    //        //    {
    //        //        Wander(speedReg);
    //        //    }
    //        //}
    //        //else
    //        //{
    //        //    Chase(speedChase);
    //        //}


    //    }

    //    void ChangeState(GuardState newState)
    //    {
    //        if (currentState == newState)
    //            return;

    //        currentState = newState;
    //    }


    //    //void WanderTarget(Vector2 newPoint)
    //    //{
    //    //    newPos = newPoint;
    //    //}

    //    //void Wander(float speed)
    //    //{
    //    //    // Move towards the target position
    //    //    transform.position = Vector2.MoveTowards(transform.position, newPos, speed * Time.deltaTime);

    //    //    if (Vector2.Distance(transform.position, newPos) < dist && newPos == A)
    //    //    {
    //    //        WanderTarget(B);
    //    //        transform.Rotate(0f, 180f, 0f);
    //    //    }
    //    //    else if (Vector2.Distance(transform.position, newPos) < dist && newPos == B)
    //    //    {
    //    //        WanderTarget(A);
    //    //        transform.Rotate(0f, 180f, 0f);
    //    //    }
    //    //}


    //    void SwitchPatrolPoint(Vector2 newPoint)
    //    {
    //        if (currentDirection == direction)
    //            return;

    //        currentDirection = direction;
    //        transform.Rotate(0f, 180f, 0f);
    //    }
    ////void WanderTarget(Vector2 newPoint)
    ////{
    ////    newPos = newPoint;
    ////}



    //    void Chase(float speed)
    //    {
    //        //Debug.Log("chase!!!");
    //        //playerLoc = PlayerBot.position;

    //        x = PlayerBot.position.x;
    //        playerLoc = new Vector2(x, transform.position.y);

    //        oldP = transform.position;
    //        transform.position = Vector2.MoveTowards(transform.position, playerLoc, speed * Time.deltaTime); //moving toward plaery
    //        newP = transform.position;

    //        //Debug.Log("OLD---->" + oldP);
    //        //Debug.Log("New---->" + newP);


    //    }
}
