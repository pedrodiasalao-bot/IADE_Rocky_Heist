using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Camera Placement")]
    public float forwardOffset = 3f;
    public float smoothTime = 0.5f;

    private Vector3 velocity = Vector3.zero;


    [Header("Bodies")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform ghost;

    private PlayerBot _playerBot; // So I can reference playerbot.cs here
    private Ghost _ghost;

    public Cheats cheatScript;

    private float startingY;
    private float startingZ;

    void Start()
    {
        cheatScript = cheatScript.GetComponent<Cheats>();
        Debug.Log(cheatScript);
        _ghost = ghost.GetComponent<Ghost>();

        startingY = transform.position.y;
        startingZ = transform.position.z;

        if (target != null)
        {
            _playerBot = target.GetComponent<PlayerBot>(); // Automatically sets the player as the target so I don't have to manually do that
            
        }
    }
    
    //test

    // Update is called once per frame
    void Update()
    {
        if (cheatScript.ghostOn)
        {
            FollowGhost();
        }
        else if (!cheatScript.ghostOn)
        {
            FollowPlayer();
        }

    }

    void FollowPlayer()
    {
        float currentDirection = (_playerBot != null) ? _playerBot.direction : 1f; // Sets currentDirection to the player's direction.

        Vector3 targetPosition = new Vector3(
            target.position.x + (currentDirection * forwardOffset), // The camera offset is positive when direction is 1 (so forward) and negative when direction is -1 (so backwards)
            startingY,
            -20f
        );

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }

    void FollowGhost()
    {
        Vector3 targetPosition = new Vector3(ghost.position.x, ghost.position.y, startingZ);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}
