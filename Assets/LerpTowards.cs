using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LerpTowards : MonoBehaviour
{
    public Transform Target;
    [SerializeField] private float amount;
    [SerializeField] private bool x;
    [SerializeField] private bool fakeorb;

    void Start()
    {
        if(fakeorb)
        {
            Target = GameObject.FindGameObjectWithTag("BigOrb").transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(!x)
        {
            if(Target != null)
            {
                transform.position = Vector3.Lerp(transform.position, Target.position, amount);
            }
        }
        else
        {
            var X = new Vector2(Target.position.x, transform.position.y);
            transform.position = Vector2.Lerp(transform.position, X, amount);
        }
    }
}
