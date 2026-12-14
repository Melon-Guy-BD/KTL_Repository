using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderLeg : MonoBehaviour
{
    [SerializeField] private float Range;
    [SerializeField] private float MoveRange;
    [SerializeField] private LayerMask Walls;
    [SerializeField] private Vector2 LegPos;
    public bool Top;
    public LineRenderer Leg;
    void Start()
    {
        ReCheckLeg();
    }


    private void ReCheckLeg()
    {
        var hit = Physics2D.CircleCastAll(transform.position, Range, Vector2.zero);
        for (int i = 0; i < hit.Length; i++)
        {
            if (hit[i].collider.gameObject.layer == 8)
            {
                var dir = new Vector2(hit[i].point.x - transform.position.x, hit[i].point.y - transform.position.y ).normalized;
                var Dist1 = Physics2D.Raycast(transform.position, dir, Mathf.Infinity, Walls);
                //print(dir);
                //Debug.DrawLine(transform.position, dir, Color.red);





                //Massive Mess of Code but i aint got time

                // -------------------- LEFT RIGHT --------------------

                if (dir == new Vector2(1, 0))
                {
                    if (Top)
                    {
                        LegPos = new Vector2(Dist1.distance, Range - Dist1.distance) + new Vector2(transform.position.x, transform.position.y);
                    }
                    else
                    {
                        LegPos = new Vector2(Dist1.distance, -(Range - Dist1.distance)) + new Vector2(transform.position.x, transform.position.y);
                    }
                }
                else if(dir == new Vector2(-1, 0))
                {
                    if (Top)
                    {
                        LegPos = new Vector2(-Dist1.distance, Range - Dist1.distance) + new Vector2(transform.position.x, transform.position.y);
                    }
                    else
                    {
                        LegPos = new Vector2(-Dist1.distance, -(Range - Dist1.distance)) + new Vector2(transform.position.x, transform.position.y);
                    }
                }
                else if (dir == new Vector2(0, 1)) // -------------------- TOP DOWN --------------------
                {
                    if (Top)
                    {
                        LegPos = new Vector2(Range - Dist1.distance, Dist1.distance) + new Vector2(transform.position.x, transform.position.y);
                    }
                    else
                    {
                        LegPos = new Vector2(-(Range - Dist1.distance), Dist1.distance) + new Vector2(transform.position.x, transform.position.y);
                    }
                }
                else if (dir == new Vector2(0, -1))
                {
                    if (Top)
                    {
                        LegPos = new Vector2(Range - Dist1.distance, -Dist1.distance) + new Vector2(transform.position.x, transform.position.y);
                    }
                    else
                    {
                        LegPos = new Vector2(-(Range - Dist1.distance), -Dist1.distance) + new Vector2(transform.position.x, transform.position.y);
                    }
                }

                // -------------------- END --------------------


                return;
            }
        }
    }

    void Update()
    {
        if(Vector2.Distance(transform.position, LegPos) > MoveRange)
        {
            ReCheckLeg();
        }
        Leg.SetPosition(0, transform.position);
        Leg.SetPosition(1, LegPos);

        
        Debug.DrawLine(transform.position, LegPos, Color.black);
    }
}




