using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraTrigger : MonoBehaviour
{
    [SerializeField] private CameraPoints CamPs;
    [SerializeField] private Transform Player;
    private Vector2 EnterPlayer;
    [SerializeField] private bool Horizontal;

    // WPO is for if the map goes to a position where it takes multiple camera movements to get there but just one to go back so using World Position Offset allows to pretend that the camera is in a higher or lower position

    [Header("For Specific Camera Changing Scenarios")]

    [SerializeField] private Vector2 WorldPositionOffset;

    [SerializeField] private bool InvertWPOWhenGoingUp;
    [SerializeField] private bool BelowGround;

    void Start()
    {
        CamPs = Camera.main.GetComponent<CameraPoints>();
        Player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (collision is BoxCollider2D)
            {
                EnterPlayer = new Vector2(Player.position.x, Player.position.y);
                //print(EnterPlayer + " --- Enter");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if(collision is BoxCollider2D)
            {
                if (Horizontal)
                {
                    if (Player.position.x > transform.position.x)
                    {
                        if (EnterPlayer.x < transform.position.x)
                        {
                            CamPs.PointIndex.x += (1 + WorldPositionOffset.x);
                            CamPs.PointIndex.y += WorldPositionOffset.y;
                        }
                    }
                    else
                    {
                        if (CamPs.PointIndex.x != 0)
                        {
                            if (EnterPlayer.x > transform.position.x)
                            {
                                CamPs.PointIndex.x -= (1 + WorldPositionOffset.x);
                                CamPs.PointIndex.y += WorldPositionOffset.y;
                            }
                        }
                    }
                }
                else
                {
                    if (Player.position.y > transform.position.y)
                    {
                        if (EnterPlayer.y < transform.position.y)
                        {
                            CamPs.PointIndex.y += (1 + WorldPositionOffset.y);
                            if(InvertWPOWhenGoingUp)
                            {
                                CamPs.PointIndex.x += -WorldPositionOffset.x;
                            }
                            else
                            {
                                CamPs.PointIndex.x += WorldPositionOffset.x;
                            }
                        }
                    }
                    else
                    {
                        if (CamPs.PointIndex.y != 0 && !BelowGround)
                        {
                            if (EnterPlayer.y > transform.position.y)
                            {
                                CamPs.PointIndex.y -= (1 + WorldPositionOffset.y);
                                CamPs.PointIndex.x += WorldPositionOffset.x;
                            }
                        }
                        else if(BelowGround)
                        {
                            if (EnterPlayer.y > transform.position.y)
                            {
                                CamPs.PointIndex.y -= (1 + WorldPositionOffset.y);
                                CamPs.PointIndex.x += WorldPositionOffset.x;
                            }
                        }
                    }
                }
                CamPs.UpdatePosition();
            }
        }
    }

    void Update()
    {
        
    }
}
