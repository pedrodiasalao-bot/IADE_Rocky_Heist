using System.Collections.Generic;
using UnityEngine;

public class BT_Script : MonoBehaviour
{
    public enum State
    {
        Success,
        Failure,
        Running
    }

    public class Inverter : Node
    {
        private Node child;
        public Inverter(Node node) { child = node; }
        public override State Evaluate()
        {
            State s = child.Evaluate();
            if (s == State.Success) return State.Failure;
            if (s == State.Failure) return State.Success;
            return State.Running;
        }
    }
    
    public bool lowHealth = false; 
    public float fleeSpeed = 4.5f;
    public float slowingRadius = 2f;
    public float lookAhead = 1.2f;
    public LayerMask obstacleLayer;
    public Transform[] waypoints;
    public string decisionText = "BT: Patrol";

    private bool setupDone = false;
    private int wpIndex = 0;
    private string lastLogged = "";
    
    // BASE NODE
    public abstract class Node
    {
        public abstract State Evaluate();
    }

    // SELECTOR
    public class Selector : Node
    {
        private List<Node> children;

        public Selector(params Node[] nodes)
        {
            children = new List<Node>(nodes);
        }

        public override State Evaluate()
        {
            foreach (Node node in children)
            {
                State result = node.Evaluate();

                if (result != State.Failure)
                    return result;
            }

            return State.Failure;
        }
    }

    // SEQUENCE
    public class Sequence : Node
    {
        private List<Node> children;

        public Sequence(params Node[] nodes)
        {
            children = new List<Node>(nodes);
        }

        public override State Evaluate()
        {
            foreach (Node node in children)
            {
                State result = node.Evaluate();

                if (result != State.Success)
                    return result;
            }

            return State.Success;
        }
    }

    // CONDITION
    public class Condition : Node
    {
        private System.Func<bool> condition;

        public Condition(System.Func<bool> condition)
        {
            this.condition = condition;
        }

        public override State Evaluate()
        {
            return condition() ? State.Success : State.Failure;
        }
    }

    // ACTION
    public class ActionNode : Node
    {
        private System.Func<State> action;

        public ActionNode(System.Func<State> action)
        {
            this.action = action;
        }

        public override State Evaluate()
        {
            return action();
        }
    }

    public Transform player;
    public Transform leftPoint;
    public Transform rightPoint;

    private Vector2 leftPosition;
    private Vector2 rightPosition;

    private bool movingRight = true;


    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float detectionRange = 5f;

    private Transform currentPoint;
    private Node root;

    private string currentBehavior = "";

    void Start()
    {
        leftPosition = leftPoint.position;
        rightPosition = rightPoint.position;

        BuildTree();
    }

    void Update()
    {
        root.Evaluate();
    }

    // BUILD BEHAVIOR TREE
    void BuildTree()
    {
        Node chase = new Sequence(
            new Condition(PlayerDetected),
            new ActionNode(Chase)
        );

        Node patrol = new ActionNode(Patrol);

        root = new Selector(
            chase,
            patrol
        );
    }

    // CONDITION
    bool PlayerDetected()
    {
        return player != null &&
            Vector2.Distance(transform.position, player.position)
            <= detectionRange;
    }

    // CHASE ACTION
    State Chase()
    {
        SetBehavior("CHASE");

        MoveTowards(player.position, chaseSpeed);

        return State.Running;
    }

    // PATROL ACTION

    State Patrol()
    {
        SetBehavior("PATROL");

        Vector2 target = movingRight ? rightPosition : leftPosition;

        if (Vector2.Distance(transform.position, target) < 0.1f)
        {
            movingRight = !movingRight;
            return State.Running;
        }

        MoveTowards(target, patrolSpeed);

        return State.Running;
    }


    // MOVEMENT

    void MoveTowards(Vector2 target, float speed)
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        float direction = target.x - transform.position.x;

        if (Mathf.Abs(direction) > 0.01f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction);
            transform.localScale = scale;
        }
    }
    
    void LateUpdate()
    {
        if (!setupDone)
        {
            setupDone = true;
            Node fleeBranch = new Sequence(new Condition(() => lowHealth && PlayerDetected()), new ActionNode(Flee));
            Node chaseBranch = new Sequence(new Condition(PlayerDetected), new ActionNode(Chase));
            Node patrolBranch = new Sequence(new Inverter(new Condition(PlayerDetected)), new ActionNode(PatrolWaypoints));
            root = new Selector(fleeBranch, chaseBranch, patrolBranch);
        }

        // Obstacle Avoidance raycast
        float dir = Mathf.Sign(transform.localScale.x);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * dir, lookAhead, obstacleLayer);
        if (hit.collider != null)
            transform.position += Vector3.up * 3f * Time.deltaTime;

        decisionText = "BT: " + currentBehavior;
        if (lastLogged != currentBehavior)
        {
            lastLogged = currentBehavior;
            Debug.Log("BT Decision: " + currentBehavior);
        }
    }

    State Flee()
    {
        SetBehavior("FLEE");
        Vector2 away = (Vector2)transform.position + ((Vector2)transform.position - (Vector2)player.position).normalized;
        MoveTowards(away, fleeSpeed);
        return State.Running;
    }

    State PatrolWaypoints()
    {
        if (waypoints == null || waypoints.Length == 0) return Patrol();
        SetBehavior("PATROL");
        Vector2 target = waypoints[wpIndex].position;
        float dist = Vector2.Distance(transform.position, target);
        if (dist < 0.2f) wpIndex = (wpIndex + 1) % waypoints.Length;

        float speedScale = Mathf.Max(Mathf.Clamp01(dist / slowingRadius), 0.3f); // Arrival
        MoveTowards(target, patrolSpeed * speedScale);
        return State.Running;
    }


    // CONSOLE OUTPUT
    void SetBehavior(string behavior)
    {
        if (currentBehavior != behavior)
        {
            currentBehavior = behavior;

            //Debug.Log("Enemy behavior: " + behavior);
        }
    }

}
