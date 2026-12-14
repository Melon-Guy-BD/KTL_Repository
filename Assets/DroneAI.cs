using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DroneAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float ForceUp;
    [SerializeField] private float ForceDown;
    [SerializeField] private float ForceRightHealthy;
    [SerializeField] private float ForceRightDying;
    [SerializeField] private Vector2 DesiredPos;
    [SerializeField] private float RotationLerp;
    [SerializeField] private float DesiredRotation;
    [SerializeField] private float RotationAcceleration;
    private float rotationD;

    [Header("States")]

    public bool TrackingPlayer;
    public bool LostSightOfPlayer;
    private bool timerStarted;
    [SerializeField] private float AggresionTime;
    [SerializeField] private float ConfusionTime;
    public bool Confused;
    public bool Idle;
    [SerializeField] private Transform Player;
    [SerializeField] private Vector2 RegularPosition;
    [SerializeField] private Vector2 ConfusedSpot;

    [SerializeField] private LayerMask Walls;
    [SerializeField] private float Range;

    [Header("Dying")]
    public float health;
    [SerializeField] private Enemy enemy;
    [SerializeField] private ParticleSystem Smoke;
    [SerializeField] private ParticleSystem Sparks;
    [SerializeField] private SpriteRenderer Eye;
    [SerializeField] private ReachTowards RT;
    [SerializeField] private LerpTowards LT;
    private bool dying;
    private bool stopRotation;


    [Header("Attacking")]

    [SerializeField] private float AttackRange;
    [SerializeField] private float TimeToAttack;
    [SerializeField] private float TimeIncreaseAmount;
    [SerializeField] private float TimeDecreaseAmount;
    [SerializeField] private float TimeTillAttack;

    [Header("Attacking Visuals")]
    [SerializeField] private LineRenderer LR;
    [SerializeField] private GameObject RedCircle;
    [SerializeField] private GameObject OrbOBJ;
    [SerializeField] private AudioSource hitsfx;

    void Start()
    {
        hitsfx = GameObject.FindGameObjectWithTag("Hitsfx").GetComponent<AudioSource>();
        RegularPosition = new Vector2(transform.position.x - 1f, transform.position.y - 0.1f);
        Player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void LostPlayer()
    {
        if(!TrackingPlayer)
        {
            ConfusedSpot = transform.position;
            Confused = true;
            Invoke("GoToIdle", ConfusionTime);
        }
    }
    private void GoToIdle()
    {
        if(!TrackingPlayer)
        {
            Confused = false;
            Idle = true;
        }
    }
    private void Attack()
    {
        hitsfx.pitch = Random.RandomRange(0.8f, 1.1f);
        hitsfx.Play();
        //print("Attack");
        TimeTillAttack = 0;
        var RC = Instantiate(RedCircle);
        RC.transform.position = Player.position;
        Player.gameObject.GetComponent<Health>().HP--;
    }

    // Update is called once per frame
    void Update()
    {

        //Is Player In EyeSight

        if(!dying)
        {
            LR.SetPosition(0, transform.position);
            LR.SetPosition(1, Player.position);
            LR.startWidth = (TimeTillAttack / TimeToAttack) * (0.13f + ((TimeTillAttack / TimeToAttack) * 0.2f));
            RaycastHit2D h = Physics2D.Raycast(transform.position, new Vector2(transform.position.x - Player.transform.position.x, transform.position.y - Player.transform.position.y).normalized, -Range, Walls);
            //Debug.DrawRay(transform.position, (new Vector2(transform.position.x - Player.transform.position.x, transform.position.y - Player.transform.position.y).normalized) * -Range, Color.red);
            if (h.collider != null)
            {
                if (h.collider.gameObject.tag == "Player")
                {
                    TrackingPlayer = true;
                    LostSightOfPlayer = false;
                    Confused = false;
                    Idle = false;
                }
                else
                {
                    if (!timerStarted)
                    {
                        TrackingPlayer = false;
                        LostSightOfPlayer = true;
                        Invoke("LostPlayer", AggresionTime);
                    }
                }
            }
            else
            {
                if (!timerStarted)
                {
                    TrackingPlayer = false;
                    LostSightOfPlayer = true;
                    Invoke("LostPlayer", AggresionTime);
                }
            }
            if(TrackingPlayer)
            {
                RaycastHit2D j = Physics2D.Raycast(transform.position, new Vector2(transform.position.x - Player.transform.position.x, transform.position.y - Player.transform.position.y).normalized, -AttackRange, Walls);
                Debug.DrawRay(transform.position, (new Vector2(transform.position.x - Player.transform.position.x, transform.position.y - Player.transform.position.y).normalized) * -AttackRange, Color.red);
                if (j.collider != null)
                {
                    if (j.collider.gameObject.tag == "Player")
                    {
                        TimeTillAttack += TimeIncreaseAmount * Time.deltaTime;
                    }
                    else
                    {
                        TimeTillAttack -= TimeIncreaseAmount * Time.deltaTime;
                    }
                }
                else
                {
                    TimeTillAttack -= TimeIncreaseAmount * Time.deltaTime;
                }
            }
            else if (TimeTillAttack > 0)
            {
                TimeTillAttack -= TimeIncreaseAmount * Time.deltaTime;
            }
            if (TimeTillAttack < 0)
            {
                TimeTillAttack = 0;
            }
        }

        if(TimeTillAttack > TimeToAttack)
        {
            Attack();
        }

        // Other stuff

        if (health < 80 && !Sparks.isPlaying)
        {
            if(!dying)
            {
                Sparks.Play();
            }
        }
        if(health < 42 && !Smoke.isPlaying)
        {
            if(!dying)
            {
                Smoke.Play();
            }
        }
        health = enemy.health;
        if(TrackingPlayer)
        {
            DesiredPos = Player.position;
            RT.enabled = true;
            LT.enabled = false;
        }
        else
        {
            RT.enabled = false;
            LT.enabled = true;
        }
        if(Confused)
        {
            DesiredPos = ConfusedSpot;
        }
        if(Idle)
        {
            DesiredPos = RegularPosition;
        }
        Debug.DrawLine(DesiredPos, DesiredPos + new Vector2(1, 10));
        if(health <= 0 && !dying)
        {
            dying = true;
            Die();
        }
    }
    private void spawnanorb()
    {
        var orb = Instantiate(OrbOBJ);
        orb.transform.position = transform.position;
        orb.GetComponent<Orb>().spawned = true;
        orb.GetComponent<Orb>().ExplodeOrb();
        orb.GetComponentInChildren<LerpTowards>().Target = Player;
    }
    private void Die()
    {
        spawnanorb();
        Invoke("spawnanorb", 0.8f);
        LR.enabled = false;
        Smoke.loop = false;
        Sparks.loop = false;
        ForceRightDying = 0;
        ForceUp = 0;
        ForceDown = 0;
        Eye.color = new Color32(170, 170, 170, 255);
        Invoke("StopRotating", 0.8f);
    }
    private void StopRotating()
    {
        stopRotation = true;
        RT.enabled = false;
    }
    private void FixedUpdate()
    {
        if (transform.position.y < DesiredPos.y)
        {
            rb.AddForce(Vector2.up * ForceUp);
        }
        else
        {
            rb.AddForce(Vector2.up * ForceDown);
        }

        if (transform.position.x < DesiredPos.x)
        {
            if(health > 42)
            {
                rb.AddForce(Vector2.right * ForceRightHealthy);
            }
            else
            {
                rb.AddForce(Vector2.right * ForceRightDying);
            }
            DesiredRotation = -10;
        }
        else
        {
            if(health > 42)
            {
                rb.AddForce(Vector2.right * -ForceRightHealthy);
            }
            else
            {
                rb.AddForce(Vector2.right * -ForceRightDying);
            }
            DesiredRotation = 10;
        }
        if(DesiredRotation == 10)
        {
            if (rotationD < DesiredRotation)
            {
                rotationD += RotationAcceleration;
            }
            if (rotationD > DesiredRotation)
            {
                rotationD = 10;
            }
        }
        else
        {
            if (rotationD < DesiredRotation)
            {
                rotationD = -10;
            }
            if (rotationD > DesiredRotation)
            {
                rotationD -= RotationAcceleration;
            }
        }
        if(stopRotation)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, rotationD);
        }
    }
}
