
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
    
    class PlanNode
    {
        public Dictionary<string, bool> state;
        public float g;
        public PlanNode parent;
        public GOAPAction action;
    }

    public Transform player;
    public Transform leftPoint;
    public Transform rightPoint;

    private Vector2 leftPosition;
    private Vector2 rightPosition;
    
    public Transform weaponPoint;
    public Transform[] waypoints;
    public float attackRange = 1.5f;
    public float lookAhead = 1.2f;
    public LayerMask obstacleLayer;
    public string decisionText = "GOAP: Patrol";

    private bool goapSetup = false;
    private int wpIndex = 0;
    private string lastPlanText = "";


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
    void LateUpdate()
    {
        if (!goapSetup)
        {
            goapSetup = true;
            worldState["HasWeapon"] = false;
            worldState["PlayerHit"] = false;
            goal.Clear();
            goal["PlayerHit"] = true;

            actions[1].preconditions["HasWeapon"] = true;
            actions[1].cost = 2;

            actions.Add(new GOAPAction("GetWeapon",
                new Dictionary<string, bool> { { "PlayerDetected", true }, { "HasWeapon", false } },
                new Dictionary<string, bool> { { "HasWeapon", true } }, 1));

            actions.Add(new GOAPAction("Attack",
                new Dictionary<string, bool> { { "PlayerDetected", true }, { "HasWeapon", true }, { "NearPlayer", true } },
                new Dictionary<string, bool> { { "PlayerHit", true } }, 1));
        }

        if (player == null) return;
        float dist = Vector2.Distance(transform.position, player.position);
        worldState["NearPlayer"] = dist <= attackRange;

        // Run A* Planner
        List<string> plan = FindAStarPlan();
        string planStr = string.Join(" -> ", plan);
        decisionText = "GOAP: " + planStr;
        if (planStr != lastPlanText)
        {
            lastPlanText = planStr;
            Debug.Log("GOAP Plan: " + planStr);
        }

        // Execute extra steps (Patrol waypoints, GetWeapon, Attack)
        if (!worldState["PlayerDetected"] && waypoints != null && waypoints.Length > 0)
        {
            Vector2 wp = waypoints[wpIndex].position;
            if (Vector2.Distance(transform.position, wp) < 0.2f) wpIndex = (wpIndex + 1) % waypoints.Length;
            SteerMove(wp, patrolSpeed);
        }
        else if (worldState["PlayerDetected"] && !worldState["HasWeapon"])
        {
            currentBehavior = "GET_WEAPON";
            Vector2 target = weaponPoint != null ? (Vector2)weaponPoint.position : (Vector2)transform.position;
            if (Vector2.Distance(transform.position, target) > 0.2f) SteerMove(target, chaseSpeed);
            else worldState["HasWeapon"] = true;
        }
        else if (worldState["NearPlayer"] && worldState["HasWeapon"] && !worldState["PlayerHit"])
        {
            worldState["PlayerHit"] = true;
            Debug.Log("GOAP: Attacked Player!");
        }
    }

    void SteerMove(Vector2 target, float speed)
    {
        float dir = Mathf.Sign(target.x - transform.position.x);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * dir, lookAhead, obstacleLayer);
        if (hit.collider != null) target += Vector2.up * 1.5f;
        MoveTowards(target, speed);
    }

    List<string> FindAStarPlan()
    {
        if (!worldState["PlayerDetected"]) return new List<string> { "Patrol" };

        var open = new List<PlanNode> { new PlanNode { state = new Dictionary<string, bool>(worldState), g = 0f } };
        int safety = 0;

        while (open.Count > 0 && safety++ < 50)
        {
            open.Sort((a, b) => (a.g + (a.state["PlayerHit"] ? 0 : 1)).CompareTo(b.g + (b.state["PlayerHit"] ? 0 : 1)));
            PlanNode curr = open[0];
            open.RemoveAt(0);

            if (curr.state["PlayerHit"])
            {
                var result = new List<string>();
                for (var n = curr; n.parent != null; n = n.parent) result.Insert(0, n.action.actionName);
                return result;
            }

            foreach (var act in actions)
            {
                if (!act.CheckPreconditions(curr.state)) continue;
                var nextState = new Dictionary<string, bool>(curr.state);
                foreach (var eff in act.effects) nextState[eff.Key] = eff.Value;
                open.Add(new PlanNode { state = nextState, g = curr.g + act.cost, parent = curr, action = act });
            }
        }
        return new List<string> { "Patrol" };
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
