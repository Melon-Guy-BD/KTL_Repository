using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spider : MonoBehaviour
{
    [SerializeField] private Transform Player;
    [SerializeField] private List<SpiderLeg> spiderlegs;
    [SerializeField] private bool UpRight;
    [SerializeField] private Vector2 LastPos;
    [SerializeField] private LerpTowards MoveTo;

    [SerializeField] private bool Dying;
    private bool deadcalled;
    [SerializeField] private Enemy enemy;
    [SerializeField] private float health;
    [SerializeField] private Rigidbody2D headrb;
    [SerializeField] private LerpTowards headlerp;
    [SerializeField] private ReachTowards EyeLerp;
    [SerializeField] private SpriteRenderer EyeSprite;
    [SerializeField] private RotateTowards headrot;
    [SerializeField] private float JumpForce;

    [SerializeField] private List<Transform> points;
    [SerializeField] private int currentPoint;
    [SerializeField] private int DesiredPoint;

    [Header("Attacking")]

    [SerializeField] private float AttackRange;
    [SerializeField] private float TimeToAttack;
    [SerializeField] private float TimeIncreaseAmount;
    [SerializeField] private float TimeDecreaseAmount;
    [SerializeField] private float TimeTillAttack;
    [SerializeField] private LayerMask Walls;
    [Header("Attacking Visuals")]
    [SerializeField] private LineRenderer LR;
    [SerializeField] private GameObject RedCircle;
    [SerializeField] private GameObject OrbOBJ;


    [SerializeField] private AudioSource hitsfx;

    void Start()
    {
        hitsfx = GameObject.FindGameObjectWithTag("Hitsfx").GetComponent<AudioSource>();
        Player = GameObject.FindGameObjectWithTag("Player").transform;
        InvokeRepeating("NextPoint", 0.3f, 0.3f);
    }
    private void NextPoint()
    {
        if (currentPoint < DesiredPoint)
        {
            currentPoint++;
        }
        if(currentPoint > DesiredPoint)
        {
            currentPoint--;
        }
        if(currentPoint < 0)
        {
            currentPoint = points.Count;
        }
        if (currentPoint > points.Count)
        {
            currentPoint = 0;
        }
        MoveTo.Target = points[currentPoint];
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
        Invoke("spawnanorb", 0.2f);
        gameObject.GetComponent<Collider2D>().enabled = false;
        headrot.enabled = false;
        headlerp.enabled = false;
        EyeLerp.enabled = false;
        EyeSprite.color = new Color(180, 180, 180, 255);
        headrb.constraints = RigidbodyConstraints2D.None;
        headrb.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
        LR.enabled = false;
        for(int i = 0; i < spiderlegs.Count; i++)
        {
            spiderlegs[i].Leg.enabled = false;
            spiderlegs[i].enabled = false;
        }
    }

    private void GoToClosest()
    {
        var nearest = points[0];
        for (int i = 0; i < points.Count; i++)
        {
            if (Vector2.Distance(points[i].position, Player.position) < Vector2.Distance(nearest.position, Player.position))
            {
                nearest = points[i];
                DesiredPoint = i;
            }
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
    void Update()
    {
        health = enemy.health;
        if(health < 0 && !deadcalled)
        {
            Dying = true;
            deadcalled = true;
            Die();
        }
        if(!Dying)
        {

            //          ATTACKING - hello futurian
            LR.SetPosition(0, transform.position);
            LR.SetPosition(1, Player.position);
            LR.startWidth = (TimeTillAttack / TimeToAttack) * (0.13f + ((TimeTillAttack / TimeToAttack) * 0.2f));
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

            if (TimeTillAttack > TimeToAttack)
            {
                Attack();
            }
            if(TimeTillAttack < 0)
            {
                TimeTillAttack = 0;
            }


            GoToClosest();
            if (LastPos.x > transform.position.x || LastPos.y > transform.position.y)
            {
                UpRight = false;
            }
            else if (LastPos.x < transform.position.x || LastPos.y < transform.position.y)
            {
                UpRight = true;
                //print(LastPos.x + " : " + transform.position.x);
            }
            LastPos = transform.position;
            if (UpRight)
            {
                for (int i = 0; i < spiderlegs.Count; i++)
                {
                    spiderlegs[i].Top = true;
                }
            }
            else
            {
                for (int i = 0; i < spiderlegs.Count; i++)
                {
                    spiderlegs[i].Top = false;
                }
            }
        }
    }
}
