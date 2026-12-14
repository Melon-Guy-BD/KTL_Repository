using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Attack : MonoBehaviour
{
    [SerializeField] private float force;
    public float damage;
    [SerializeField] private Item items;
    [SerializeField] private GameObject itemContainer;

    [Header("Explosives")]

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Attacking at;


    [SerializeField] private float DamageRadius;


    [SerializeField] private bool Explosive;
    [SerializeField] private bool TimedExplosive;

    [SerializeField] private GameObject Explosion;

    [SerializeField] private GameObject AttachedObject;
    [SerializeField] private float ExplosionForce;
    [SerializeField] private GameObject uhForm;
    [SerializeField] private LerpTowards LP;

    [SerializeField] private GameObject AttachedEnemy;
    [SerializeField] private LayerMask Walls;
    [SerializeField] private AudioSource explo;


    [Header("Rock")]

    [SerializeField] private bool Rock;
    //[SerializeField] private float RollEffect;

    private void Awake()
    {
        Physics2D.IgnoreLayerCollision(9, 10);
        Physics2D.IgnoreLayerCollision(10, 10);
    }
    void Start()
    {
        explo = GameObject.FindGameObjectWithTag("Explosion").GetComponent<AudioSource>();
        if (TimedExplosive)
        {
            Invoke("Explode", 2f);
        }
        var p = GameObject.FindGameObjectWithTag("Player");
        rb.AddForce(transform.right * force, ForceMode2D.Impulse);
        if (Explosive)
        {
            at = p.GetComponent<Attacking>();
            at.ActiveExplosives.Add(gameObject.GetComponent<Attack>());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Explode()   
    {
        Instantiate(Explosion, transform.position, transform.rotation);
        if(AttachedObject != null)
        {
            AttachedObject.GetComponent<Rigidbody2D>().AddForce(transform.right * ExplosionForce, ForceMode2D.Force);
        }
        if (AttachedEnemy != null)
        {
            if (AttachedEnemy.GetComponent<Enemy>() != null)
            {
                AttachedEnemy.GetComponent<Enemy>().health -= damage;
            }
        }
        var h = Physics2D.CircleCastAll(transform.position, DamageRadius, Vector2.zero);
        Debug.DrawRay(transform.position, transform.up * DamageRadius, Color.yellow, 1f);
        for(int  i = 0; i < h.Length; i++)
        {
                if (h[i].collider.gameObject.tag == "Enemy")
                {
                    if(h[i].collider.gameObject.GetComponent<Enemy>() != null)
                    {
                        h[i].collider.gameObject.GetComponent<Enemy>().health -= damage;
                    }
                }

        }
        Camera.main.GetComponent<ScreenShake>().ShakeScreen = true;
        explo.Play();
        Destroy(this.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(Explosive || TimedExplosive)
        {
            if(collision.gameObject.tag == "Enemy")
            {
                var T = Instantiate(uhForm);
                T.transform.position = transform.position;
                T.transform.parent = collision.gameObject.transform;
                LP.Target = T.transform;
                rb.velocity = Vector2.zero;
                rb.simulated = false;
                AttachedEnemy = collision.gameObject;
            }
            else
            {
                rb.velocity = Vector2.zero;
                rb.simulated = false;
            }
            if(collision.gameObject.GetComponent<Rigidbody2D>() != null)
            {
                AttachedObject = collision.gameObject;
            }
        }
        if(Rock)
        {
            AttachedEnemy = collision.gameObject;
            if (AttachedEnemy != null)
            {
                if (AttachedEnemy.GetComponent<Enemy>() != null)
                {
                    AttachedEnemy.GetComponent<Enemy>().health -= damage;
                }
            }
            var IC = Instantiate(itemContainer);
            IC.GetComponent<Items>().item = items;
            IC.transform.position = transform.position;
            IC.transform.rotation = transform.rotation;
            IC.GetComponent<Items>().setup();
            //print(IC.GetComponentInChildren<Rigidbody2D>().gameObject.name);
            //IC.GetComponentInChildren<Rigidbody2D>().AddForce(rb.velocity.normalized * RollEffect, ForceMode2D.Impulse);
            Destroy(gameObject);
        }
    }
}
