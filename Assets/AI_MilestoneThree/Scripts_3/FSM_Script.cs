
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
        Debug.Log(movingRight);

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

        Debug.Log("State Changed: " + currentState +
                  " -> " + newState);

        currentState = newState;
    }
}

