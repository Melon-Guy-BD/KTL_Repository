using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ReachTowards : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform targetstayPos;
    [SerializeField] private float distance;
    [SerializeField] private float amount;
    [SerializeField] private bool TargetIsPlayer;
    [SerializeField] private float Zfloat;
    void Start()
    {
        if(TargetIsPlayer)
        {
            target = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        var dir = new Vector2(targetstayPos.position.x - target.position.x, targetstayPos.position.y -  target.position.y).normalized;
        transform.position = Vector2.Lerp(transform.position, (-dir * distance) + new Vector2(targetstayPos.position.x, targetstayPos.position.y), amount);
        transform.position = new Vector3(transform.position.x, transform.position.y, Zfloat);
    }
}
