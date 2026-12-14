using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IgnorePlayerCollisions : MonoBehaviour
{
    [SerializeField] private Collider2D mycollider;
    void Start()
    {
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>().IgnoreCollisionsWithPlayer(mycollider, true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
