using UnityEngine;

/// <summary>
/// This code give players the ability to look
/// </summary>

public class PlayerLook : MonoBehaviour
{
    //references
    [SerializeField] private Transform player;
    [SerializeField] private Transform camT;

    //important values
    [Header("Necessary Values")]
    [SerializeField] private float sensitivity;
    [Range(0, 90)] [SerializeField] private float topClamp, bottomClamp;

    float mouseX, mouseY; //for input
    float xRot; //convert input to rotation

    //wall run tilt
    /*
    public WallRun wr;
    public float wallRunTilt;
    public float rotationAcceleration;
    */
    float zTilt;
    

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; //hide and lock cursor
        zTilt = 0f;
    }

    private void Update()
    {
        //get the input from input manager
        mouseX = Input.GetAxis("Mouse X") * sensitivity;
        mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        //convert inputs to values useful for rotation
        xRot -= mouseY;

        xRot = Mathf.Clamp(xRot, -bottomClamp, topClamp); //clamp up-down looking so that player doesn't die of head twist

        /*
        if (wr.isWallRunning)
        {
            zTilt = wr.wallLeft ? Mathf.Lerp(zTilt, -wallRunTilt, rotationAcceleration) : Mathf.Lerp(zTilt, wallRunTilt, rotationAcceleration);
        }

        else
        {
            zTilt = Mathf.Lerp(zTilt, 0, rotationAcceleration);
        }
        */
         

        camT.localRotation = Quaternion.Euler(xRot, 0f, zTilt); //change the camera's position
        player.Rotate(Vector3.up * mouseX);

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            player.Rotate(Vector3.up * 180f);
        }
    }

}

