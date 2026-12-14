using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateTowards : MonoBehaviour
{
    [SerializeField] private Transform Target;
    [SerializeField] private float turnspeed;
    [SerializeField] private bool TargetIsPlayer;

    void Start()
    {
        if(TargetIsPlayer)
        {
            Target = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 dir = transform.position - Target.position;
        transform.up = dir;
    }
}
