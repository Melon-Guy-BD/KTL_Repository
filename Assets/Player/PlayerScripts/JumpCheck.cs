using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpCheck : MonoBehaviour
{
    public bool canjump;
    [SerializeField] private bool Prejump;
    [SerializeField] private PlayerMovement PM;
    public bool CanPreJump;
    public bool CanGoDown;
    public Collider2D TwoWay;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!Prejump)
        {
            if (collision.gameObject.tag == "TwoWay")
            {
                CanGoDown = true;
                TwoWay = collision.gameObject.GetComponent<Collider2D>();
            }
        }
        if (collision.gameObject.layer == 8)
        {
            if(Prejump)
            {
                CanPreJump = true;
            }
            else
            {
                canjump = true;
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 8)
        {
            if (!Prejump)
            {
                canjump = false;
                /*if (collision.gameObject.tag == "TwoWay")
                {
                    PM.UnTwoWay();
                    CanGoDown = false;
                    TwoWay = null;
                }*/
            }
            else
            {
                CanPreJump = false;
            }
        }
    }
}
