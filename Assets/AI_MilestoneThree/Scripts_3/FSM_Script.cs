
using UnityEngine;

public class FSM_Script : MonoBehaviour
{
    public enum State
    {
        Patrol,
        Chase,
        Hit
    }

    public State currentState = State.Patrol;


    public Transform player;
    public Transform leftPoint;
    public Transform rightPoint;

    private Vector2 leftPosition;
    private Vector2 rightPosition;


    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float chaseRange = 5f;
    
    public float hitRange = 1.5f;
    public float slowingRadius = 2f;
    public float lookAhead = 1.2f;
    public LayerMask obstacleLayer;
    public Transform[] waypoints;
    public string decisionText = "FSM: Patrol";

    private int wpIndex = 0;
    private State prevState;

    private Rigidbody2D rb;
    private bool movingRight = true;
    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        leftPosition = leftPoint.position;
        rightPosition = rightPoint.position;
    }

    void Update()
    {
        // Check for state transitions
        CheckTransitions();

        // Execute current state
        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                break;

            case State.Chase:
                Chase();
                break;
        }
    }

    void CheckTransitions()
    {
        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        // Patrol -> Chase
        if (currentState == State.Patrol &&
            distance <= chaseRange)
        {
            ChangeState(State.Chase);
        }

        // Chase -> Patrol
        if (currentState == State.Chase &&
            distance > chaseRange)
        {
            ChangeState(State.Patrol);
        }
    }

    void Patrol()
    {
        Vector2 target = movingRight ? rightPosition : leftPosition;

        float direction = Mathf.Sign(target.x - transform.position.x);

        rb.linearVelocity = new Vector2(direction * patrolSpeed, rb.linearVelocity.y);

        if (Mathf.Abs(transform.position.x - target.x) < 0.1f)
        {
            movingRight = !movingRight;
        }
    }

    void Chase()
    {
        Vector2 direction =
            (player.position - transform.position).normalized;

        rb.linearVelocity = new Vector2(
            direction.x * chaseSpeed,
            rb.linearVelocity.y
        );
    }

    void ChangeState(State newState)
    {
        if (currentState == newState)
            return;

        //Debug.Log("State Changed: " + currentState +
        //          " -> " + newState);

        currentState = newState;
    }
    void LateUpdate()
    {
        if (player == null) return;
        float dist = Vector2.Distance(transform.position, player.position);

        // Transition to/from Hit state
        if (currentState == State.Chase && dist <= hitRange)
            currentState = State.Hit;
        else if (currentState == State.Hit && dist > hitRange)
            currentState = State.Chase;

        if (currentState != prevState)
        {
            Debug.Log("FSM State: " + currentState);
            prevState = currentState;
        }

        // State actions + Steering
        if (currentState == State.Patrol && waypoints.Length > 0)
        {
            Vector2 target = waypoints[wpIndex].position;
            float d = Vector2.Distance(transform.position, target);
            if (d < 0.2f) wpIndex = (wpIndex + 1) % waypoints.Length;

            float speedScale = Mathf.Clamp01(d / slowingRadius); // Arrival
            float dir = Mathf.Sign(target.x - transform.position.x);
            rb.linearVelocity = new Vector2(dir * patrolSpeed * Mathf.Max(speedScale, 0.3f), rb.linearVelocity.y);
            AvoidObstacle(dir);
        }
        else if (currentState == State.Chase)
        {
            AvoidObstacle(Mathf.Sign(player.position.x - transform.position.x));
        }
        else if (currentState == State.Hit)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
           
        }

        decisionText = "FSM: " + currentState;
    }

    void AvoidObstacle(float dir)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * dir, lookAhead, obstacleLayer);
        if (hit.collider != null && Mathf.Abs(rb.linearVelocity.y) < 0.05f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 6f);
    }
}

