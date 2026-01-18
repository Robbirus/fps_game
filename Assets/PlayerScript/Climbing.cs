using System;
using UnityEngine;

public class Climbing : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform orientation;
    [SerializeField]
    private Rigidbody rigidbody;
    [SerializeField]
    private PlayerMovement playerMovement;
    [SerializeField]
    private LayerMask whatIsWall;

    [Header("Climbing")]
    [SerializeField]
    private float climbSpeed;
    [SerializeField]
    private float maxClimbTime;

    private float climbTimer;

    private bool climbing;

    [Header("ClimbJumping")]
    [SerializeField]
    private float climbJumpUpForce;
    [SerializeField]
    private float climbJumpBackForce;
    [SerializeField]
    private KeyCode jumpKey = KeyCode.Space;
    [SerializeField]
    private int climbJumps;

    private int climbJumpsLeft;

    [Header("Detection")]
    [SerializeField]
    private float detectionLength;
    [SerializeField]
    private float sphereCastRadius;
    [SerializeField]
    private float maxWallLookAngle;

    private float wallLookAngle;
   
    private RaycastHit frontWallHit;
    private bool wallFront;

    private Transform lastWall;
    private Vector3 lastWallNormal;

    [SerializeField]
    private float minWallNormalAngleChange;


    [Header("Exiting")]
    [SerializeField]
    private bool exitingWall;
    [SerializeField]
    private float exitWallTime;

    private float exitWallTimer;

    private void Update()
    {
        WallCheck();
        StateMachine();

        if(climbing && !exitingWall)
        {
            ClimbingMovement();
        }
    }

    private void StateMachine()
    {
        // State 1 - Climbing
        if (wallFront && Input.GetKey(KeyCode.W) && wallLookAngle < maxWallLookAngle && !exitingWall)
        {
            // Start Climbing
            if (!climbing && climbTimer > 0)
            {
                StartClimbing();
            }

            // Timer
            if(climbTimer > 0)
            {
                climbTimer -= Time.deltaTime;
            }

            if(climbTimer < 0)
            {
                StopClimbing();
            }
        }

        // State 2 - Exiting
        else if (exitingWall)
        {
            if (climbing)
            {
                StopClimbing();

            }
            if (exitWallTimer > 0)
            {
                exitWallTimer -= Time.deltaTime;
            }
            else
            {
                exitingWall = false;
            }
        }

        // State 3 - None
        else
        {
            // Stop Climbing
            if (climbing) StopClimbing();
        }

        if(wallFront && Input.GetKeyDown(jumpKey) && climbing && climbJumpsLeft > 0)
        {
            ClimbJump();
        }
    }


    private void WallCheck()
    {
        wallFront = Physics.SphereCast(transform.position, sphereCastRadius, orientation.forward, out frontWallHit, detectionLength, whatIsWall);
        wallLookAngle = Vector3.Angle(orientation.forward, -frontWallHit.normal);

        bool newWall = frontWallHit.transform != lastWall || Mathf.Abs(Vector3.Angle(lastWallNormal, frontWallHit.normal)) > minWallNormalAngleChange;

        if ((wallFront && newWall) || playerMovement.IsGrounded())
        {
            climbTimer = maxClimbTime;
            climbJumpsLeft = climbJumps;
        }
    }

    private void StartClimbing()
    {
        climbing = true;
        playerMovement.SetClimbing(true);

        lastWall = frontWallHit.transform;
        lastWallNormal = frontWallHit.normal;
    }

    private void ClimbingMovement()
    {
        rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, climbSpeed, rigidbody.linearVelocity.z);
    }

    private void StopClimbing()
    {
        climbing = false;
        playerMovement.SetClimbing(false);
    }

    private void ClimbJump()
    {
        exitingWall = true;
        exitWallTimer = exitWallTime;

        Vector3 forceToApply = transform.up * climbJumpUpForce + frontWallHit.normal * climbJumpBackForce;

        rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, 0f, rigidbody.linearVelocity.z);
        rigidbody.AddForce(forceToApply, ForceMode.Impulse);

        climbJumpsLeft--;
    }

    public bool IsExitingWall()
    {
        return this.exitingWall;
    }
}
