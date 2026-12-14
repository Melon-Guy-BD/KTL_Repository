using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attacking : MonoBehaviour
{
    public GameObject Attack;
    [SerializeField] private Transform Right;
    [SerializeField] private Transform Left;
    [SerializeField] private Transform Down;
    [SerializeField] private Transform Up;
    private float Xdir;
    private float Xlook;

    public float FireRate;
    private float timer;

    [Header("Explosives")]

    public List<Attack> ActiveExplosives;
    [SerializeField] private float TimeBetweenExplosions;


    [SerializeField] private Inventory inv;
    [SerializeField] private AudioSource throwsfx;

    void Start()
    {
        
    }
    public void ExplodeBombs()
    {
        for (int i = 0; i < ActiveExplosives.Count; i++)
        {
            ActiveExplosives[i].Invoke("Explode", (i+1) * TimeBetweenExplosions);
        }
        ActiveExplosives.Clear();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        Xdir = Input.GetAxisRaw("Horizontal");
        if(Xdir != 0)
        {
            Xlook = Xdir;
        }
        if(Input.GetKeyDown(KeyCode.C))
        {
            ExplodeBombs();
        }
        if(Input.GetKeyDown(KeyCode.X) && timer <= 0f)
        {
            if(Attack != null)
            {
                if(Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.K))
                {
                    var atk = Instantiate(Attack);
                    atk.transform.position = Down.position;
                    atk.transform.rotation = Down.rotation;
                    Attack = null;
                }
                if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.I))
                {
                    if (Attack != null)
                    {
                        var atk = Instantiate(Attack);
                        atk.transform.position = Up.position;
                        atk.transform.rotation = Up.rotation;
                        Attack = null;
                    }
                }
                if (Attack != null)
                {

                    if (Xlook > 0)
                    {
                        var atk = Instantiate(Attack);
                        atk.transform.position = Right.position;
                        atk.transform.rotation = Right.rotation;
                    }
                    else
                    {
                        var atk = Instantiate(Attack);
                        atk.transform.position = Left.position;
                        atk.transform.rotation = Left.rotation;
                    }
                }
                timer = FireRate;
                Attack = null;
                inv.UseItem();
                throwsfx.Play();
            }
        }
    }

}
