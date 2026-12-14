using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class Orb : MonoBehaviour
{
    public bool TouchingPlayer;
    [SerializeField] private ParticleSystem P1;
    [SerializeField] private ParticleSystem P2;
    [SerializeField] private GameObject orb;
    [SerializeField] private LerpTowards orbLT;
    [SerializeField] private Animator orb2;
    [SerializeField] private AudioSource absor;
    private bool exploded;
    public bool spawned;
    private void Start()
    {
        absor = GameObject.FindGameObjectWithTag("Absorb").GetComponent<AudioSource>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (other is BoxCollider2D)
            {
                TouchingPlayer = true;
            }
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (other is BoxCollider2D)
            {
                TouchingPlayer = false;
            }
        }
    }
    public void ExplodeOrb()
    {
        orb2.enabled = false;
        orbLT.enabled = true;
        //P1.Play();
        Invoke("p2", 1f);
        gameObject.GetComponent<BoxCollider2D>().enabled = false;
        /*if(gameObject.GetComponentInChildren<BoxCollider2D>() != null)
        {
            gameObject.GetComponentInChildren<BoxCollider2D>().enabled = false;
        }*/
    }
    private void p2()
    {
        absor = GameObject.FindGameObjectWithTag("Absorb").GetComponent<AudioSource>();
        absor.pitch = Random.RandomRange(0.8f, 1.1f);
        absor.Play();
        P2.Play();
        P2.gameObject.transform.parent = null;
        Destroy(orb);
        Destroy(P2.gameObject, 5f);
        Camera.main.GetComponent<ElectricityCount>().OrbCount++;
    }
    private void Update()
    {
        if(TouchingPlayer)
        {
            if(Input.GetKeyDown(KeyCode.LeftShift))
            {
                if(!exploded)
                {
                    ExplodeOrb();
                }
            }
        }
    }
}
