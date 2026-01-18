using UnityEngine;
using DG.Tweening;

public class PlayerCam : MonoBehaviour
{ 
    [SerializeField]
    private float sensX = 200;
    [SerializeField]
    private float sensY = 200;
    [SerializeField]
    private Transform orientation;
    [SerializeField]
    private Transform camHolder;

    private float xRotation;
    private float yRotation;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    private void Update()
    {
        // Get Mouse Input
        float mouseX = Input.GetAxisRaw("Mouse X") * sensX * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * sensY * Time.deltaTime * sensY;

        yRotation += mouseX;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Rotate Cam and Orientation
        camHolder.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    public void DoFov(float endValue)
    {
        GetComponent<Camera>().DOFieldOfView(endValue, 0.25f);
    }

    public void DoTitl(float zTitl)
    {
        transform.DOLocalRotate(new Vector3(0, 0, zTitl), 0.25f);
    }

    public float GetSensX()
    {
        return sensX;
    }
    
    public float GetSensY()
    {
        return sensY;
    }

    public void SetSensX(float sensX)
    {
        this.sensX = sensX;
    }

    public void SetSensY(float sensY)
    {
        this.sensY = sensY;
    }
}
