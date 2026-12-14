using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickingUp : MonoBehaviour
{
    [SerializeField] private float Range;
    [SerializeField] private LayerMask Walls;
    [SerializeField] private GameObject CanPickup;
    [SerializeField] private GameObject LastPick;
    [SerializeField] private Inventory inv;
    [SerializeField] private List<GameObject> pickupables;
    [SerializeField] private GameObject LookingAtIndicator;
    [SerializeField] private AudioSource Pickup;
    [SerializeField] private AudioSource Select;
    
    void Start()
    {
        
    }
    void Update()
    {
        if(LastPick != CanPickup)
        {
            Select.pitch = Random.RandomRange(0.8f, 1.1f);
            Select.Play();
        }
        LastPick = CanPickup;

        if(CanPickup != null)
        {
            LookingAtIndicator.SetActive(true);
            LookingAtIndicator.transform.position = new Vector3(CanPickup.transform.position.x, CanPickup.transform.position.y, LookingAtIndicator.transform.position.z);
        }
        else
        {
            LookingAtIndicator.SetActive(false);
        }


        /* Detect nearest object within range 
        
           Honestly some pretty slick code im pretty proud of myself on this like the grappling stuff on this is .. yikes absolutely horrible but i think i got it unspagetified here

        */



        var hit = Physics2D.CircleCastAll(transform.position, Range, Vector2.zero);
        if(hit.Length > 0)
        {
            pickupables.Clear();
            for (int i = 0; i < hit.Length; i++)
            {
                if (hit[i].collider.gameObject.tag == "Item")
                {
                    pickupables.Add(hit[i].collider.gameObject);
                }
            }
            if(pickupables.Count > 0)
            {
                var nearest = pickupables[0];
                var dist = Vector2.Distance(transform.position, nearest.transform.position);
                if (pickupables.Count > 1)
                {
                    for (int i = 0; i < pickupables.Count; i++)
                    {
                        var Dist2 = Vector2.Distance(transform.position, pickupables[i].transform.position);
                        if (Dist2 < dist)
                        {
                            nearest = pickupables[i];
                            dist = Dist2;
                        }
                    }
                }
                RaycastHit2D h = Physics2D.Raycast(transform.position, new Vector2(transform.position.x - nearest.transform.position.x, transform.position.y - nearest.transform.position.y).normalized, -Range, Walls);
                Debug.DrawRay(transform.position, (new Vector2(transform.position.x - nearest.transform.position.x, transform.position.y - nearest.transform.position.y).normalized) * -Range, Color.red);
                if(nearest != null && h.collider.gameObject != null)
                {
                    if (h.collider.gameObject == nearest)
                    {
                        CanPickup = nearest;
                    }
                    else
                    {
                        CanPickup = null;
                    }
                }
                else
                {
                    CanPickup = null;
                }
            }
        }
        if(pickupables.Count == 0)
        {
            CanPickup = null;
        }
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (CanPickup != null)
            {
                inv.PickUpItem(CanPickup);
                Pickup.pitch = Random.RandomRange(0.8f, 1.1f);
                Pickup.Play();
                CanPickup = null;
            }
            else
            {
                inv.DropItem();
                CanPickup = null;
            }
        }
    }
}
