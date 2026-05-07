using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    //some references
    public CharacterController controller;
    public Transform orientation;
    public Transform playerCam;

    //some values
    public float walkSpeed = 125f, runSpeed = 187.5f;//the players walk and run speed
    float speed; //the players actual speed
    public float gravity = -9.81f; //gravity
    public bool useGravity = true; //does the player use gravity?
    public bool useMovement = true; //does the player use the movement from this script?
    public float jumpHeight = 3f; //jumping height

    //double jumping shenanigans
    public float totalJumps = 2;
    float currentJumps;

    //Input variables
    float x, z;
    Vector3 move;

    //groundchecking variables
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundmask;
    public bool isGrounded;

    //Velocity on y axis
    public Vector3 gravVel;

    //Velocity on all axes (has a tendency to reduce to zero)
    public Vector3 velocity;
    public float drag; //control the tendency of the velocity to reduce to zero

    //coyote time values
    float coyoteTime = 0.2f;
    float coyoteTimeCounter;
    //jump buffering values
    float jumpBufferTime = 0.2f;
    float jumpBufferTimeCounter;

    //speed with which to dash
    public float dashSpeed;

    //stamina
    public float maxStamina;
    float stamina;
    public float staminaRegenTime;

    //crouch-sprinting variables
    Vector3 originalScale;
    public float crouchScaleMult;
    bool canUncrouch;
    bool didCrouch;

    //air speed
    public float airSpeed = 187.5f * 1.5f;

    //the particles that appear when you dash
    public ParticleSystem forwardD, backD, leftD, rightD;

    State state;

    private enum State
    {
        Normal, 
        HookShotFlying,
    }

    Vector3 hookShotPos;

    public float hookShotSpeedMin = 15f;
    public float hookShotSpeedMax = 80f;

    public float defaultHookShotSpeed = 10f;

    private void Start()
    {
        originalScale = transform.localScale;
        speed = walkSpeed;
        velocity = Vector3.zero;

        stamina = maxStamina;

        currentJumps = totalJumps;

        gravVel = Vector3.zero;
        velocity = Vector3.zero;

        state = State.Normal;
    }

    void Update()
    {
        switch (state)
        {
            case State.Normal:
                Move();
                break;

            case State.HookShotFlying:
                HandleHookShotMovement();
                break;
            default:
                break;
        }
    }

    void Move()
    {
        //ground and uncrouching checks
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundmask);
        canUncrouch = !Physics.Raycast(orientation.position, Vector3.up, 2f);

        //coyote time setting
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        //force the player on the ground if they are grounded
        if (isGrounded && gravVel.y < 0)
        {
            gravVel.y = -2f;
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

        //get the inputs
        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        move = (orientation.right * x + orientation.forward * z); //set the move vector (intentionally not normalized)

        //crouch sprinting and speed controls
        if (!isGrounded)
        {
            speed = airSpeed;
        }

        else
        {
            if (Input.GetButton("Crouch"))
            {
                transform.localScale = originalScale / crouchScaleMult;
                speed = runSpeed;
                didCrouch = true;
            }
            else if (!Input.GetButton("Crouch") && canUncrouch)
            {
                //move the player a bit up to prevent them from falling through the ground when they uncrouch
                if (didCrouch)
                {
                    controller.Move(new Vector3(0, 2f, 0));
                    didCrouch = false;
                }

                transform.localScale = originalScale;
                speed = walkSpeed;
            }
        }

        if (useMovement)
        {
            velocity = move * speed; //add move vector to velocity
        }

        //jumping with buffering and coyote time
        if (jumpBufferTimeCounter > 0f && coyoteTimeCounter > 0f)
        {
            Jump(jumpHeight);

            jumpBufferTimeCounter = 0f;
        }

        //air jumping
        if (!isGrounded && currentJumps > 0 && jumpBufferTimeCounter > 0f)
        {
            Jump(jumpHeight);
        }

        else if (isGrounded)
        {
            currentJumps = totalJumps;
        }

        //slight bugfixing to prevent character getting stuck on ceilings while jumping
        if (!canUncrouch && !isGrounded)
        {
            gravVel.y = -1f;
        }

        //dashing
        if (Input.GetButtonDown("Dash") && stamina >= 1f)
        {
            Dash();
        }

        //stamina regen
        if (stamina <= maxStamina)
        {
            stamina += staminaRegenTime * Time.deltaTime;
        }

        if (useGravity)
        {
            //add the gravity
            gravVel.y += gravity * Time.deltaTime;

            controller.Move(gravVel * Time.deltaTime);
        }

        //make the velocity tend to go to Vector3.zero aka (0, 0, 0)
        if (velocity.magnitude != 0)
        {
            velocity = Vector3.Lerp(velocity, Vector3.zero, drag);
        }

        HandleHookShotStart();
        controller.Move(velocity * Time.deltaTime); //make the player move based on velocity

    }

    //Dashing
    void Dash()
    {
        stamina -= 1;
        //if the player is moving
        if (move.magnitude != 0)
        {
            
            //control the particle systems
            if (z > 0)
            {
                forwardD.Play();
            }

            if (z < 0)
            {
                backD.Play();
            }

            if (x < 0)
            {
                leftD.Play();
            }

            if (x > 0)
            {
                rightD.Play();
            }

            
            //dash
            velocity += move * dashSpeed;
        }

        //else if player is not moving
        else
        {
            //dash based on where the player is looking
            velocity += orientation.forward * dashSpeed;

            forwardD.Play();
        }
    }

    //Jumping
    public void Jump(float jumpForce)
    {
        gravVel.y = Mathf.Sqrt(jumpForce * -2f * gravity);

        currentJumps--;
    }

    //Eplosive force
    public void AddExplosiveForceCC(Vector3 origin, float forceAm)
    {
        Vector3 heading = transform.position - origin;
        float distance = heading.magnitude;
        Vector3 direction = heading / distance;

        float forceMagnitude = forceAm / distance;

        Vector3 explosiveForce = direction * forceMagnitude;

        velocity += explosiveForce;
    }

    void HandleHookShotStart()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if(Physics.Raycast(playerCam.position, playerCam.forward, out RaycastHit hit))
            {
                state = State.HookShotFlying;
                hookShotPos = hit.point;
            }
        }
    }

    void HandleHookShotMovement()
    {
        Vector3 hookShotDir = (hookShotPos - transform.position).normalized;

        float hookShotSpeed = Mathf.Clamp(Vector3.Distance(transform.position, hookShotPos), hookShotSpeedMin, hookShotSpeedMax) * defaultHookShotSpeed;
        float speedMult = 2f;

        controller.Move(hookShotDir * hookShotSpeed * speedMult * Time.deltaTime); //make the player move based on velocity
        
        if(Vector3.Distance(transform.position, hookShotPos) < 3f)
        {
            state = State.Normal;
            gravVel.y = -2f;
        }

        //hookshot cancel
        if (Input.GetKeyDown(KeyCode.F))
        {
            state = State.Normal;
        }
    }
}