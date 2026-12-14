using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private Transform Hand;
    [SerializeField] private GameObject ObjPlaceHolder;
    [SerializeField] private Attacking atk;
    public Item item;
    void Start()
    {
        
    }
    public void PickUpItem(GameObject items)
    {
        if(ObjPlaceHolder != null)
        {
            DropItem();
        }
        atk.Attack = items.GetComponentInParent<Items>().item.PhysicalItem;
        items.GetComponentInParent<LerpTowards>().Target = Hand;
        items.GetComponent<Collider2D>().enabled = false;
        items.GetComponent<Rigidbody2D>().simulated = false;
        items.tag = "Untagged";
        ObjPlaceHolder = items;
    }
    public void DropItem()
    {
        atk.Attack = null;
        if(ObjPlaceHolder != null)
        {
            ObjPlaceHolder.GetComponent<LerpTowards>().Target = null;
            ObjPlaceHolder.GetComponent<Collider2D>().enabled = true;
            ObjPlaceHolder.GetComponent<Rigidbody2D>().simulated = true;
            ObjPlaceHolder.tag = "Item";
            ObjPlaceHolder = null;
        }
    }
    public void UseItem()
    {
        Destroy(ObjPlaceHolder);
    }
    void Update()
    {
        
    }
}
