using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Grappling : MonoBehaviour
{
    [SerializeField] private List<GrapplePoint> GrapplePoints;
    [SerializeField] private GameObject GrappledTo;
    [SerializeField] private GameObject CanGrappleTo;
    [SerializeField] private float MaxDistance;

    public bool CurrentlyGrappling;
    
    [SerializeField] private DistanceJoint2D Joint;
    [SerializeField] private PlayerMovement PM;
    [SerializeField] private LayerMask playerlayer;


    [SerializeField] private LineRenderer GrappleLine;
    [SerializeField] private float LineSpeed;
    void Start()
    {
        var x = GameObject.FindGameObjectsWithTag("GrapplePoint");
        for(int i = 0; i < x.Length; i++)
        {
            GrapplePoints.Add(x[i].GetComponent<GrapplePoint>());
        }
    }

    private void GrappleTo(GameObject Gm)
    {
        if(!PM.Climbing)
        {
            if (Gm != null)
            {
                GrappledTo = Gm;
                Joint.connectedAnchor = Gm.transform.position;
                Joint.enabled = true;
                CurrentlyGrappling = true;
            }
        }
    }


    public void UnGrapple(bool InGround)
    {
        if(GrappledTo != null)
        {
            GrappledTo.GetComponent<GrapplePoint>().chosen = false;
        }
        GrappledTo = null;
        if (PM.rb.velocity.x > 0)
        {
            PM.FlungLeft = false;
        }
        else
        {
            PM.FlungLeft = true;
        }
        if(!InGround)
        {
            PM.PretendRBX = PM.rb.velocity.x;
        }
        Joint.enabled = false;
        CurrentlyGrappling = false;
    }
    void Update()
    {
        GrappleLine.SetPosition(0, transform.position);
        if (!CurrentlyGrappling)
        {
            GrappleLine.SetPosition(1, transform.position);
            if(CanGrappleTo != null)
            {
                CanGrappleTo.GetComponent<GrapplePoint>().CanBeChosen = true;
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                GrappleTo(CanGrappleTo);
            }
        }
        else
        {
            GrappleLine.SetPosition(1, Vector3.Lerp(GrappleLine.GetPosition(1), GrappledTo.transform.position, LineSpeed));
            GrappledTo.GetComponent<GrapplePoint>().chosen = true;
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Z))
            {
                UnGrapple(false);
            }
        }
        var hit = Physics2D.CircleCastAll(transform.position, MaxDistance, Vector2.zero);
        
        //Debug.DrawLine(transform.position, new Vector2(transform.position.x, transform.position.y) + (Vector2.up * MaxDistance), Color.red);
        
        GrapplePoints.Clear();
        for (int i = 0; i < hit.Length; i++)
        {
            if (hit[i].collider.gameObject.tag == "GrapplePoint")
            {
                GrapplePoints.Add(hit[i].collider.gameObject.GetComponent<GrapplePoint>());
            }
        }
        if(GrapplePoints.Count > 1)
        {
            var Nearest = GrapplePoints[0].gameObject;
            var Dist = Vector2.Distance(transform.position, Nearest.transform.position);
            for(int i = 0; i < GrapplePoints.Count; i++)
            {
                var Dist2 = Vector2.Distance(transform.position, GrapplePoints[i].transform.position);

                if(Dist2 < Dist)
                {
                    Nearest = GrapplePoints[i].gameObject;
                    Dist = Dist2;
                }
            }
            RaycastHit2D h = Physics2D.Raycast(transform.position, (new Vector2(transform.position.x - Nearest.transform.position.x, transform.position.y - Nearest.transform.position.y).normalized), -MaxDistance, playerlayer);
            Debug.DrawRay(transform.position, (new Vector2(transform.position.x - Nearest.transform.position.x, transform.position.y - Nearest.transform.position.y).normalized) * -MaxDistance, Color.red);
            if (h.collider.gameObject == Nearest)
            {
                if(Nearest != CanGrappleTo)
                {
                    if(CanGrappleTo != null)
                    {
                        CanGrappleTo.GetComponent<GrapplePoint>().CanBeChosen = false;
                    }
                    CanGrappleTo = Nearest;
                }
            }
            else
            {
                if (null != CanGrappleTo)
                {
                    CanGrappleTo.GetComponent<GrapplePoint>().CanBeChosen = false;
                    CanGrappleTo = null;
                }
            }
            
        }
        else if(GrapplePoints.Count == 1)
        {
            RaycastHit2D h = Physics2D.Raycast(transform.position, (new Vector2(transform.position.x - GrapplePoints[0].transform.position.x, transform.position.y - GrapplePoints[0].transform.position.y).normalized), -MaxDistance, playerlayer);
            if (h.collider.gameObject == GrapplePoints[0].gameObject)
            {
                if (GrapplePoints[0].gameObject != CanGrappleTo)
                {
                    if (CanGrappleTo != null)
                    {
                        CanGrappleTo.GetComponent<GrapplePoint>().CanBeChosen = false;
                    }
                    CanGrappleTo = GrapplePoints[0].gameObject;
                }
            }
            else
            {
                if (null != CanGrappleTo)
                {
                    CanGrappleTo.GetComponent<GrapplePoint>().CanBeChosen = false;
                    CanGrappleTo = null;
                }
            }
        }
        else
        {
            if (null != CanGrappleTo)
            {
                CanGrappleTo.GetComponent<GrapplePoint>().CanBeChosen = false;
                CanGrappleTo = null;
            }
        }
    }
}
