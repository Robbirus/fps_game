using UnityEngine;

public class Sliding : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform orientation;
    [SerializeField]
    private Transform playerObj;

    private Rigidbody rb;
    private PlayerMovement playerMovement;

    [Header("Sliding")]
    [SerializeField]
    private float maxSlideTime;
    [SerializeField]
    private float slideForce;

    private float slideTimer;

    [SerializeField]
    private float slideYScale;    
    
    private float startYScale;

    [Header("Keybinds")]
    [SerializeField]
    private KeyCode slideKey = KeyCode.LeftControl;

    private float horizontalInput;
    private float verticalInput;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerMovement = GetComponent<PlayerMovement>();
        startYScale = playerObj.localScale.y;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(slideKey) && (horizontalInput != 0 || verticalInput != 0))
        {
            StartSlide();
        }

        if(Input.GetKeyUp(slideKey) && playerMovement.IsSliding())
        {
            StopSlide();
        }
    }

    private void FixedUpdate()
    {
        if (playerMovement.IsSliding())
        {
            SlidingMovement();
        }
    }

    private void StartSlide()
    {
        playerMovement.SetSliding(true);

        playerObj.localScale = new Vector3(playerObj.localScale.x, slideYScale, playerObj.localScale.z);
        rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);

        slideTimer = maxSlideTime;
    }

    private void SlidingMovement()
    {
        Vector3 inputDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // Sliding normal
        if(!playerMovement.OnSlope() || rb.linearVelocity.y > -0.1f)
        {
            rb.AddForce(inputDirection.normalized * slideForce, ForceMode.Force);

            slideTimer -= Time.fixedDeltaTime;
        }

        // Sliding on a slope
        else
        {
            rb.AddForce(playerMovement.GetSlopeMoveDirection(inputDirection) * slideForce, ForceMode.Force);
        }

        if (slideTimer <= 0)
        {
            StopSlide();
        }
    }

    private void StopSlide()
    {
        playerMovement.SetSliding(false);
        playerObj.localScale = new Vector3(playerObj.localScale.x, startYScale, playerObj.localScale.z);
    }
}
