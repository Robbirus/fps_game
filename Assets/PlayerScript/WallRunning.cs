using UnityEngine;

public class WallRunning : MonoBehaviour
{
    [Header("Wallrunning")]
    [SerializeField]
    private LayerMask whatIsWall;
    [SerializeField]
    private LayerMask whatIsGround;
    [SerializeField]
    private float wallRunForce;
    [SerializeField]
    private float wallJumpUpForce;
    [SerializeField]
    private float wallJumpSideForce;
    [SerializeField]
    private float wallClimbSpeed;
    [SerializeField]
    private float maxWallRunTime;
    
    private float wallRunTimer;

    [Header("Input")]
    [SerializeField]
    private KeyCode jumpKey = KeyCode.Space;
    [SerializeField]
    private KeyCode upwardsRunKey = KeyCode.LeftShift;
    [SerializeField]
    private KeyCode downwardsRunKey = KeyCode.LeftControl;

    private bool upwardsRunning;
    private bool downwardsRunning;
    private float horizontalInput;
    private float verticalInput;

    [Header("Detection")]
    [SerializeField]
    private float wallCheckDistance;
    [SerializeField]
    private float minJumpHeight;

    private RaycastHit leftWallHit;
    private RaycastHit rightWallHit;
    private bool wallLeft;
    private bool wallRight;

    [Header("Exiting")]
    private bool exitingWall;
    [SerializeField]
    private float exitWallTime;

    private float exitWallTimer;

    [Header("Gravity")]
    [SerializeField]
    private bool useGravity;
    [SerializeField]
    private float gravityCounterForce;


    [Header("References")]
    [SerializeField]
    private Transform orientation;
    [SerializeField]
    private PlayerCam cam;

    private PlayerMovement playerMovement;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        CheckForWall();
        StateMachine();
    }

    private void FixedUpdate()
    {
        if (playerMovement.IsWallrunning())
        {
            WallRunningMovement();
        }
    }

    private void CheckForWall()
    {
        wallRight = Physics.Raycast(transform.position, orientation.right, out rightWallHit, wallCheckDistance, whatIsWall);
        wallLeft = Physics.Raycast(transform.position, -orientation.right, out leftWallHit, wallCheckDistance, whatIsWall);
    }

    private bool AboveGround()
    {
        return !Physics.Raycast(transform.position, Vector3.down, minJumpHeight, whatIsGround);
    }

    private void StateMachine()
    {
        // Getting Inputs
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        upwardsRunning = Input.GetKey(upwardsRunKey);
        downwardsRunning = Input.GetKey(downwardsRunKey);

        // State 1 - Wallrunning
        if ((wallLeft || wallRight) && verticalInput > 0 && AboveGround() && !exitingWall)
        {
            if (!playerMovement.IsWallrunning())
            {
                StartWallRun();
            }

            // Wallrun Timer
            if (wallRunTimer > 0)
            {
                wallRunTimer -= Time.deltaTime;
            }

            if(wallRunTimer <= 0 && playerMovement.IsWallrunning())
            {
                exitingWall = true;
                exitWallTimer = exitWallTime;
            }

            // Wall jump
            if (Input.GetKeyDown(jumpKey))
            {
                WallJump();
            }
        }

        // State 2 - Exiting
        else if (exitingWall)
        {
            if (playerMovement.IsWallrunning())
            {
                StopWallRun();
            }

            if(exitWallTimer > 0)
            {
                exitWallTimer -= Time.deltaTime;
            }

            if(exitWallTimer <= 0)
            {
                exitingWall = false;
            }
        }

        // State 3 - None
        else
        {
            if (playerMovement.IsWallrunning())
            {
                StopWallRun();
            }
        }
        
    }
    
    private void StartWallRun()
    {
        playerMovement.SetWallrunning(true);

        wallRunTimer = maxWallRunTime;

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // Apply Camera Effects
        cam.DoFov(80f);
        if (wallLeft)
        {
            cam.DoTitl(-5f);
        }
        if (wallRight)
        {
            cam.DoTitl(5f);
        }
    }

    private void WallRunningMovement()
    {
        rb.useGravity = useGravity;

        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;

        Vector3 wallForward = Vector3.Cross(wallNormal, transform.up);

        if ((orientation.forward - wallForward).magnitude > (orientation.forward - -wallForward).magnitude)
        {
            wallForward = -wallForward;
        }

        // Forward Force
        rb.AddForce(wallForward * wallRunForce, ForceMode.Force);

        // Upwards/Downwards Force
        if(upwardsRunning)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, wallClimbSpeed, rb.linearVelocity.z);
        }

        if (downwardsRunning)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -wallClimbSpeed, rb.linearVelocity.z);
        }

        // Push Player Towards Wall
        if (!(wallLeft && horizontalInput > 0) && !(wallRight && horizontalInput < 0))
        {
            rb.AddForce(-wallNormal * 100f, ForceMode.Force);
        }

        // Weaken Gravity
        if (useGravity)
        {
            rb.AddForce(transform.up * gravityCounterForce, ForceMode.Force);
        }
    }

    private void StopWallRun()
    {
        playerMovement.SetWallrunning(false);

        // Reset Camera Effects
        cam.DoFov(80f);
        cam.DoTitl(0f);
    }

    private void WallJump()
    {
        // enter exiting state
        exitingWall = true;
        exitWallTimer = exitWallTime;


        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;
        Vector3 forceToApply = transform.up * wallJumpUpForce + wallNormal * wallJumpSideForce;

        // Add Force
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(forceToApply, ForceMode.Impulse);
    }
}
