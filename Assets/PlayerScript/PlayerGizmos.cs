using UnityEngine;

public class PlayerGizmos : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform orientation;
    [SerializeField]
    private Rigidbody rb;
    [SerializeField]
    private LayerMask whatIsWall;

    [Header("Detection Distances")]
    [SerializeField]
    private float wallCheckDistance = 0.5f;
    [SerializeField]
    private float ledgeCheckDistance = 1f;
    [SerializeField]
    private float ledgeHeightOffset = 1.2f;
    [SerializeField]
    private float climbCheckDistance = 0.5f;

    private bool canWallrun;
    private bool canLedgeGrab;
    private bool canClimb;

    private void Update()
    {
        CheckWallrun();
        CheckLedgeGrab();
        CheckClimb();
    }

    void CheckWallrun()
    {
        canWallrun = Physics.Raycast(transform.position, orientation.right, wallCheckDistance, whatIsWall) ||
                     Physics.Raycast(transform.position, -orientation.right, wallCheckDistance, whatIsWall);
    }

    void CheckLedgeGrab()
    {
        Vector3 ledgeCheckOrigin = transform.position + Vector3.up * ledgeHeightOffset;
        canLedgeGrab = Physics.Raycast(ledgeCheckOrigin, orientation.forward, ledgeCheckDistance, whatIsWall);
    }

    void CheckClimb()
    {
        Vector3 climbCheckOrigin = transform.position + Vector3.up * (ledgeHeightOffset * 0.5f);
        canClimb = Physics.Raycast(climbCheckOrigin, orientation.forward, climbCheckDistance, whatIsWall);
    }

    private void OnDrawGizmos()
    {
        if (orientation == null)
            return;

        // WALLRUN Gizmo
        Gizmos.color = canWallrun ? Color.green : Color.red;
        Gizmos.DrawLine(transform.position, transform.position + orientation.right * wallCheckDistance);
        Gizmos.DrawLine(transform.position, transform.position + -orientation.right * wallCheckDistance);

        // LEDGE GRAB Gizmo
        Vector3 ledgeOrigin = transform.position + Vector3.up * ledgeHeightOffset;
        Gizmos.color = canLedgeGrab ? Color.cyan : Color.gray;
        Gizmos.DrawLine(ledgeOrigin, ledgeOrigin + orientation.forward * ledgeCheckDistance);

        // CLIMB Gizmo
        Vector3 climbOrigin = transform.position + Vector3.up * (ledgeHeightOffset * 0.5f);
        Gizmos.color = canClimb ? Color.yellow : new Color(1f, 0.5f, 0f);
        Gizmos.DrawLine(climbOrigin, climbOrigin + orientation.forward * climbCheckDistance);

        // Player Forward Debug Arrow
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, orientation.forward * 1.5f);
    }
}
