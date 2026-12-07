
using System.Collections.Generic;
using UnityEngine;

public class GOAP_Script : MonoBehaviour
{
    enum State
    {
        Running,
        Success,
        Failure
    }

    public Transform player;
    public Transform leftPoint;
    public Transform rightPoint;

    private Vector2 leftPosition;
    private Vector2 rightPosition;


    public float patrolSpeed = 2f;

    public float chaseSpeed = 4f;

    private bool movingRight = true;

    public float detectionRange = 5f;

    Dictionary<string, bool> worldState =
        new Dictionary<string, bool>();

    Dictionary<string, bool> goal =
        new Dictionary<string, bool>();

    List<GOAPAction> actions = new List<GOAPAction>();

    string currentBehavior = "";

    void Start()
    {
        worldState["PlayerDetected"] = false;
        worldState["NearPlayer"] = false;

        goal["NearPlayer"] = true;

        CreateActions();

        leftPosition = leftPoint.position;
        rightPosition = rightPoint.position;

        Debug.Log("GOAP: Enemy initialized");
    }

    void CreateActions()
    {
        actions.Add(new GOAPAction(
            "Patrol",
            new Dictionary<string, bool>
            {
                { "PlayerDetected", false }
            },
            new Dictionary<string, bool>(),
            2
        ));

        actions.Add(new GOAPAction(
            "Chase Player",
            new Dictionary<string, bool>
            {
                { "PlayerDetected", true }
            },
            new Dictionary<string, bool>
            {
                { "NearPlayer", true }
            },
            1
        ));
    }

    void Update()
    {
        DetectPlayer();

        UpdateAI();

        if (currentBehavior == "PATROL")
            Patrol();

        else if (currentBehavior == "CHASE")
            Chase();
    }

    void UpdateAI()
    {
        GOAPAction action = Plan();

        if (action == null)
        {
            Debug.LogWarning("GOAP: No action available!");
            return;
        }

        Debug.Log("GOAP: Selected action: " + action.actionName);

        if (action.actionName == "Patrol")
            SetBehavior("PATROL");

        else if (action.actionName == "Chase Player")
            SetBehavior("CHASE");
    }

    GOAPAction Plan()
    {
        GOAPAction bestAction = null;

        foreach (GOAPAction action in actions)
        {
            if (!action.CheckPreconditions(worldState))
                continue;

            if (bestAction == null ||
                action.cost < bestAction.cost)
            {
                bestAction = action;
            }
        }

        return bestAction;
    }

    void SetBehavior(string behavior)
    {
        if (currentBehavior == behavior)
            return;

        currentBehavior = behavior;

        Debug.Log("GOAP: Behavior changed to " + behavior);
    }

    // PATROL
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

    // CHASE
    State Chase()
    {
        if (player == null)
            return State.Failure;

        Vector2 target = player.position;

        MoveTowards(target, chaseSpeed);

        return State.Running;
    }

    void MoveTowards(Vector2 target, float speed)
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );
    }

    // PLAYER DETECTION
    void DetectPlayer()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        bool detected = distance <= detectionRange;

        if (worldState["PlayerDetected"] != detected)
        {
            worldState["PlayerDetected"] = detected;

            if (detected)
                Debug.Log("GOAP: Player detected!");
            else
                Debug.Log("GOAP: Player lost!");
        }
    }
}

public class GOAPAction
{
    public string actionName;
    public Dictionary<string, bool> preconditions;
    public Dictionary<string, bool> effects;
    public int cost;

    public GOAPAction(
        string name,
        Dictionary<string, bool> pre,
        Dictionary<string, bool> eff,
        int actionCost)
    {
        actionName = name;
        preconditions = pre;
        effects = eff;
        cost = actionCost;
    }

    public bool CheckPreconditions(
        Dictionary<string, bool> state)
    {
        foreach (var condition in preconditions)
        {
            if (!state.ContainsKey(condition.Key) ||
                state[condition.Key] != condition.Value)
                return false;
        }

        return true;
    }
}
