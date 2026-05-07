using UnityEngine;

public class PlayerMovePlus : MonoBehaviour
{
   
    //all of this improves jumping
    //coyote time values
    public float coyoteTime = 0.2f;
    float coyoteTimeCounter;
    //jump buffering values
    public float jumpBufferTime = 0.2f;
    float jumpBufferTimeCounter;

    public CharacterController cc;

    public float moveSpeed;

    float x, z;
    Vector3 move;

    public bool isGrounded;
    public bool isSomethingAbove;
    public Transform groundCheck;
    public Transform head;
    public float groundDist;
    public LayerMask ground;

    public float gravity;
    Vector3 velocity;

    public float jumpForce;

    private void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDist, ground);
        isSomethingAbove = Physics.CheckSphere(head.position, groundDist, ground);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        x = Input.GetAxisRaw("Horizontal");
        z = Input.GetAxisRaw("Vertical");

        move = (transform.forward * z + transform.right * x).normalized * moveSpeed * Time.deltaTime;

        cc.Move(move);

        //gravity
        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }

        //jump buffering
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferTimeCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferTimeCounter -= Time.deltaTime;
        }

        //coyote timing
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (coyoteTimeCounter > 0f && jumpBufferTimeCounter > 0f)
        {
            velocity.y = Mathf.Sqrt(-2 * gravity * jumpForce);
            jumpBufferTimeCounter = 0f;
        }

        if (isSomethingAbove)
        {
            velocity.y = -1;
        }

        cc.Move(velocity);
    }

}
