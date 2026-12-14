using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private AudioSource jump;

    [Header("Speed Inputs")]
    public Rigidbody2D rb;
    private float ActualSpeed;
    [SerializeField] private float Xdir;
    [SerializeField] private float Xmovement;
    private bool turning;
    [Header("Speed Settings")]
    [SerializeField] private float Speed;
    [SerializeField] private float Acceleration;
    [SerializeField] private float Decceleration;
    [SerializeField] private float AirDecel;
    [SerializeField] private float TurnSpeed;
    [SerializeField] private float AirTurnSpeed;


    [Header("Jumping")]
    [SerializeField] private float JumpForce;
    [SerializeField] private JumpCheck JC;
    [SerializeField] private JumpCheck JBC;

    [SerializeField] private bool GoingToJump;



    [Header("Crouching")]
    [SerializeField] private float CrouchSpeed;
    [SerializeField] private bool Crouched;
    [SerializeField] private CapsuleCollider2D HitBox;
    [SerializeField] private Vector2 StandingSize;
    [SerializeField] private Vector2 StandingPos;
    [SerializeField] private Vector2 CrouchSize;
    [SerializeField] private Vector2 CrouchPos;
    [SerializeField] private Vector2 HeadCrouchPos;
    [SerializeField] private Vector2 HeadStandPos;
    [SerializeField] private Transform HeadOrientation;

    [Header("Climbing")]

    [SerializeField] private Collisions col;
    public bool Climbing;
    [SerializeField] private LerpTowards lerp;
    [SerializeField] private float ClimbSpeed;
    [SerializeField] private bool ClimbingBuffer;


    [Header("Two Way Platforms")]

    [SerializeField] private List<Collider2D> colls;
    [SerializeField] private bool gonedown;


    [Header("WallJumping")]

    [SerializeField] private float WallSlideSpeed;
    [SerializeField] private float WallDistance;
    [SerializeField] private Vector2 WallDistanceFromPlayer;
    [SerializeField] private bool WallSliding;  // Meant to be CanWallSlide but i forgort
    [SerializeField] private bool IsWallSliding;
    [SerializeField] private bool FacingLeft;
    [SerializeField] private float JumpOffTime;
    [SerializeField] private bool WallJumping;
    [SerializeField] private float WallJumpPower;


    [Header("Grappling")]

    [SerializeField] private Grappling GP;
    public float PretendRBX;
    public bool FlungLeft;




    void Start()
    {
        
    }

    private void UnWallJump()
    {
        WallJumping = false;
    }

    void Update()
    {
        if(health.dead) return;

        // Movement

        if(!WallJumping)
        {
            if (!Climbing)
            {
                Xdir = Input.GetAxisRaw("Horizontal");
            }
            else
            {
                Xdir = 0;
            }
        }


        // wall sliding

        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x + WallDistanceFromPlayer.x, transform.position.y - (WallDistance / 2)), Vector2.up);
        Debug.DrawRay(new Vector2(transform.position.x + WallDistanceFromPlayer.x, transform.position.y - (WallDistance / 2)), Vector2.up * WallDistance, Color.red);
        RaycastHit2D hit2 = Physics2D.Raycast(new Vector2(transform.position.x + WallDistanceFromPlayer.y, transform.position.y - (WallDistance/2)), Vector2.up);
        Debug.DrawRay(new Vector2(transform.position.x + WallDistanceFromPlayer.y, transform.position.y - (WallDistance / 2)    ), Vector2.up * WallDistance, Color.red);


        if (hit.collider != null && hit.distance < WallDistance)
        {
            if(hit.collider.gameObject.layer == 8)
            {
                WallSliding = true;
                FacingLeft = false;
            }
            else
            {
                IsWallSliding = false;
                WallSliding = false;
            }
        }
        else if(hit2.collider != null && hit2.distance < WallDistance)
        {
            if(hit2.collider.gameObject.layer == 8)
            {
                WallSliding = true;
                FacingLeft = true;
            }
            else
            {
                WallSliding = false;
            }
        }
        else
        {
            IsWallSliding = false;
            WallSliding = false;
        }

        if(WallSliding && !JC.canjump)
        {
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.J))
            {
                if(!FacingLeft)
                {
                    IsWallSliding = true;
                }
            }
            else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.L))
            {
                if (FacingLeft)
                {
                    IsWallSliding = true;
                }
            }
            else
            {
                IsWallSliding = false;
            }
            if (WallSliding && !WallJumping)
            {
                rb.velocity = new Vector2(rb.velocity.x, -WallSlideSpeed);
                if (FacingLeft)
                {
                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        rb.velocity = new Vector2(rb.velocity.x, WallJumpPower);
                        Xdir = 1;
                        WallJumping = true;
                        Invoke("UnWallJump", JumpOffTime);
                    }
                }
                if(!FacingLeft)
                {
                    
                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        rb.velocity = new Vector2(rb.velocity.x, WallJumpPower);        
                        Xdir = -1;
                        WallJumping = true;
                        Invoke("UnWallJump", JumpOffTime);
                    }
                }
            }
        }
        

        // Crouching

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.K))
        {
            Crouched = true;
        }
        if(Input.GetKeyUp(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.K))
        {
            Crouched = false;
        }
        if(Crouched)
        {
            HitBox.size = CrouchSize;
            HitBox.offset = CrouchPos;
            HeadOrientation.localPosition = new Vector3(HeadCrouchPos.x, HeadCrouchPos.y, HeadOrientation.localPosition.z);
        }
        else
        {
            HitBox.size = StandingSize;
            HitBox.offset = StandingPos;
            HeadOrientation.localPosition = new Vector3(HeadStandPos.x, HeadStandPos.y, HeadOrientation.localPosition.z);
        }


        // Jumping


        if (Input.GetKeyDown(KeyCode.Z))
        {
            if(JC.canjump)
            {
                rb.velocity = new Vector2(rb.velocity.x, JumpForce);
                jump.pitch = Random.RandomRange(0.8f, 1.1f);
                jump.Play();
            }
            else
            {
                if(JBC.CanPreJump)
                {
                    GoingToJump = true;
                }
            }
        }

        // Jump Buffer

        if(GoingToJump)
        {
            if(!JBC.CanPreJump)
            {
                GoingToJump = false;
            }
            if(JC.canjump)
            {
                rb.velocity = new Vector2(rb.velocity.x, JumpForce);
                jump.pitch = Random.RandomRange(0.8f, 1.1f);
                jump.Play();
            }
        }


        // Two Way Platforms

        if(JC.CanGoDown)
        {
            if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.K))
            {
                TwoWay();
            }
        }


        // Climbing

        if (col.CanClimb)
        {
            if(!Climbing && !ClimbingBuffer)
            {
                if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.I))
                {
                    Climbing = true;
                    rb.velocity = new Vector2(rb.velocity.x, 0);
                }
            }
        }
        else
        {
            Climbing = false;
        }

        if(Climbing)
        {
            lerp.enabled = true;
            lerp.Target = col.Pole.transform;
            rb.gravityScale = 0;
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.I))
            {
                rb.velocity = new Vector2(rb.velocity.x, ClimbSpeed);
            }
            else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.K))
            {
                rb.velocity = new Vector2(rb.velocity.x, -ClimbSpeed);
            }
            else
            {
                rb.velocity = new Vector2(rb.velocity.x, 0);
            }
            if (Input.GetKeyDown(KeyCode.Z))
            {
                rb.velocity = new Vector2(rb.velocity.x, JumpForce);
                jump.pitch = Random.RandomRange(0.8f, 1.1f);
                jump.Play();
                Climbing = false;
                ClimbingBuffer = true;
                Invoke("ClimbBuffer", 0.2f);
            }
        }
        else
        {
            lerp.enabled = false;
            rb.gravityScale = 1;
        }

    }

    private void ClimbBuffer()
    {
        ClimbingBuffer = false;
    }

    public void UnTwoWay()
    {
        if(gonedown)
        {
            for (int i = 0; i < colls.Count; i++)
            {
                Physics2D.IgnoreCollision(colls[i], JC.TwoWay, false);
            }
        }
        gonedown = false;
    }
    private void TwoWay()
    {
        for (int i = 0; i < colls.Count; i++)
        {
            Physics2D.IgnoreCollision(colls[i], JC.TwoWay, true);
        }
        gonedown = true;
    }


    private void FixedUpdate()
    {
        if(Climbing)
        {
            if (FlungLeft)
            {
                PretendRBX += (Decceleration * 2);
            }
            else
            {
                PretendRBX -= (Decceleration * 2);
            }
        }
        if (Xdir == 0)
        {
            if (ActualSpeed > 0)
            {
                if (JC.canjump)
                {
                    ActualSpeed -= Decceleration;
                }
                else
                {
                    ActualSpeed -= AirDecel;
                }
            }
            if (ActualSpeed < 0)
            {
                ActualSpeed = 0;
            }
            if (ActualSpeed == 0)
            {
                Xmovement = 0;
            }
        }
        else
        {
            if (FlungLeft)
            {
                PretendRBX += Decceleration;
            }
            else
            {
                PretendRBX -= Decceleration;
            }
            if (Xmovement != Xdir)
            {
                turning = true;
                    if (!JC.canjump)
                    {
                        ActualSpeed -= AirTurnSpeed;
                    }
                    else
                    {
                        ActualSpeed -= TurnSpeed;
                    }
                    if (ActualSpeed < 0)
                    {
                        ActualSpeed = 0;
                        turning = false;
                    }
            }
            if(!turning)
            {
                Xmovement = Xdir;
                if(!Crouched)
                {
                    if (ActualSpeed < Speed)
                    {
                        ActualSpeed += Acceleration;
                    }

                    if (ActualSpeed > Speed)
                    {
                        ActualSpeed = Speed;
                    }
                }
                else
                {
                    if (ActualSpeed < CrouchSpeed)
                    {
                        ActualSpeed += Acceleration;
                    }

                    if (ActualSpeed > CrouchSpeed)
                    {
                        ActualSpeed = CrouchSpeed;
                    }
                }
            }
        }
        if (FlungLeft)
        {
            if (PretendRBX > 0)
            {
                PretendRBX = 0;
            }
        }
        else
        {
            if (PretendRBX < 0)
            {
                PretendRBX = 0;
            }
        }
        if (!GP.CurrentlyGrappling)
        {
            rb.velocity = new Vector2((ActualSpeed * Xmovement) + PretendRBX, rb.velocity.y);
        }
    }

    public void IgnoreCollisionsWithPlayer(Collider2D yourCollider, bool TF)
    {
        for (int i = 0; i < colls.Count; i++)
        {
            Physics2D.IgnoreCollision(colls[i], yourCollider, TF);
        }
    }

}
