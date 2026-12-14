using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Collisions : MonoBehaviour
{
    public bool CanClimb;
    public GameObject Pole;
    [SerializeField] private bool InGroundCheck;
    [SerializeField] private Grappling g;
    [SerializeField] private PlayerMovement PM;
    [SerializeField] private JumpCheck JC;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!InGroundCheck)
        {
            if (collision.gameObject.tag == "Climable")
            {
                CanClimb = true;
                Pole = collision.gameObject;
            }
        }
        else
        {
            if(collision.gameObject.layer == 8)
            {
                g.UnGrapple(true);
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!InGroundCheck)
        {
            if (collision.gameObject.tag == "Climable")
            {
                CanClimb = false;
                Pole = null;
            }
        }
        else
        {
                if (collision.gameObject.tag == "TwoWay")
                {
                    PM.UnTwoWay();
                    JC.CanGoDown = false;
                    JC.TwoWay = null;
                }
        }
    }
}
